using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;



namespace InnerCodex
{
    internal sealed partial class CamDevice : IDisposable
    {
        private IGraph graph;
        private IBuilder builder;
        private object source, sink;
        private IGrabber grabber;
        private FrameReceiver receiver;

        private static object Create(string clsid)
        {
            return Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid(clsid), true));
        }

        // 建立 DirectShow 取像流程。攝影機輸出經 Sample Grabber 轉交程式，最後由 Null Renderer 接收，不另開播放視窗。
        internal void Start(bool configure, Action<string> report)
        {
            if (graph != null) return;
            if (String.IsNullOrEmpty(MonikerId))
                throw new InvalidOperationException("無法辨識所選攝影機，請重新連接。");
            graph = (IGraph)Create("E436EBB3-524F-11CE-9F53-0020AF0BA770");
            builder = (IBuilder)Create("BF87B6E1-8C27-11D0-B3F0-00AA003761C5");
            builder.SetFiltergraph(graph);
            report("BindToMoniker");
            source = Marshal.BindToMoniker(MonikerId);
            grabber = (IGrabber)Create("C1F400A0-3F08-11D3-9F0B-006008039E37");
            sink = Create("C1F400A4-3F08-11D3-9F0B-006008039E37");
            report("AddFilter");
            graph.AddFilter((IFilter)source, "Camera");
            graph.AddFilter((IFilter)grabber, "RGB");
            graph.AddFilter((IFilter)sink, "Null Renderer");

            Guid video = new Guid("73646976-0000-0010-8000-00AA00389B71");
            Guid capture = new Guid("FB6C4281-0353-11D1-905F-0000C0CC16BA");
            if (configure) SelectFormat(capture, video, report);
            report("設定 RGB24");
            var format = new MediaType {
                major = video,
                subtype = new Guid("E436EB7D-524F-11CE-9F53-0020AF0BA770"),
                formatType = new Guid("05589F80-C356-11CE-BF01-00AA0055595A")
            };
            grabber.SetMediaType(ref format);
            report("RenderStream");
            builder.RenderStream(ref capture, ref video, source, (IFilter)grabber, (IFilter)sink);
            MediaType actual;
            grabber.GetConnectedMediaType(out actual);
            try
            {
                // VIDEOINFOHEADER 的 BITMAPINFOHEADER 從位元組 48 開始。
                if (actual.formatType != format.formatType || actual.size < 88 ||
                    actual.data == IntPtr.Zero || Marshal.ReadInt16(actual.data, 62) != 24)
                    throw new InvalidOperationException("攝影機未提供可用的 RGB24 畫面。");
                receiver = new FrameReceiver(Marshal.ReadInt32(actual.data, 52),
                                             Marshal.ReadInt32(actual.data, 56));
            }
            finally
            {
                Marshal.FreeCoTaskMem(actual.data);
                if (actual.unknown != IntPtr.Zero) Marshal.Release(actual.unknown);
            }
            // 模式 1 使用 BufferCB 接收像素緩衝區，模式 0 才會呼叫 SampleCB。
            grabber.SetCallback(receiver, 1);
            report("Run");
            ((IControl)graph).Run();
        }

        internal bool HasFrame { get { return receiver != null && receiver.HasFrame; } }

        public Bitmap TakeFrame()
        {
            var current = receiver;
            return current == null ? null : current.TakeFrame();
        }

        // 先停止串流並解除回呼，再逐一釋放 COM 介面，讓下次取像可以重新開啟裝置。
        public void Stop()
        {
            if (graph == null) return;
            try { ((IControl)graph).Stop(); }
            catch (COMException) { /* 拔除裝置後仍需釋放其他介面。 */ }
            if (grabber != null)
            {
                try { grabber.SetCallback(null, 1); }
                catch (COMException) { }
            }
            Release(ref builder);
            Release(ref sink);
            Release(ref grabber);
            Release(ref source);
            Release(ref graph);
            receiver = null;
        }

        public void Dispose() { Stop(); }

        private static void Release<T>(ref T value) where T : class
        {
            if (value != null) Marshal.ReleaseComObject(value);
            value = null;
        }

        // DirectShow 在背景執行回呼。只保留最新一幀，避免畫面更新排隊。
        [ComVisible(true), ClassInterface(ClassInterfaceType.None)]
        private sealed class FrameReceiver : IFrameCallback
        {
            private readonly int width, height, stride;
            private readonly bool bottomUp;
            private readonly byte[] pixels;
            private volatile bool ready;
            internal bool HasFrame { get { return ready; } }

            public FrameReceiver(int w, int h)
            {
                width = w;
                height = Math.Abs(h);
                // RGB 點陣圖高度為正時，來源第一列在畫面底部；複製到預覽圖時需反轉列順序。
                bottomUp = h > 0;
                // RGB24 每個像素佔 3 個位元組，每列長度需向上補齊為 4 的倍數。
                stride = checked((width * 3 + 3) & ~3);
                pixels = new byte[checked(stride * height)];
            }

            public int SampleCB(double time, IntPtr sample) { return 0; }

            // 來源指標只在回呼期間有效。離開前複製至自有緩衝區，並以同一把鎖避免預覽讀到半張影像。
            public int BufferCB(double time, IntPtr data, int length)
            {
                if (length < pixels.Length || data == IntPtr.Zero) return 0;
                lock (pixels)
                {
                    Marshal.Copy(data, pixels, 0, pixels.Length);
                    ready = true;
                }
                return 0;
            }

            public Bitmap TakeFrame()
            {
                lock (pixels)
                {
                    // 同一幀只交付一次。沒有新資料時回傳 null，主表單據此判斷影像是否逾時。
                    if (!ready) return null;
                    ready = false;
                    var image = new Bitmap(width, height, PixelFormat.Format24bppRgb);
                    try
                    {
                        var bits = image.LockBits(new Rectangle(0, 0, width, height),
                            ImageLockMode.WriteOnly, image.PixelFormat);
                        try
                        {
                            for (int y = 0; y < height; y++)
                            {
                                int row = bottomUp ? height - 1 - y : y;
                                Marshal.Copy(pixels, row * stride, IntPtr.Add(bits.Scan0, y * bits.Stride), stride);
                            }
                        }
                        finally { image.UnlockBits(bits); }
                        return image;
                    }
                    catch { image.Dispose(); throw; }
                }
            }
        }

        // DirectShow COM 介面，方法順序需與原生 vtable 一致。
        [StructLayout(LayoutKind.Sequential)]
        private struct MediaType
        {
            public Guid major, subtype;
            public int fixedSize, compressed, sampleSize;
            public Guid formatType;
            public IntPtr unknown;
            public int size;
            public IntPtr data;
        }

        [ComImport, Guid("56A86895-0AD4-11CE-B03A-0020AF0BA770"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IFilter { }

        [ComImport, Guid("56A868A9-0AD4-11CE-B03A-0020AF0BA770"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IGraph
        {
            void AddFilter(IFilter filter, [MarshalAs(UnmanagedType.LPWStr)] string name);
        }

        [ComImport, Guid("93E5A4E0-2D50-11D2-ABFA-00A0C9C6E38D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IBuilder
        {
            void SetFiltergraph(IGraph graph);
            void GetFiltergraph();
            void SetOutputFileName();
            void FindInterface(ref Guid category, ref Guid type, IFilter filter, ref Guid iid, out IStreamConfig config);
            void RenderStream(ref Guid category, ref Guid type, [MarshalAs(UnmanagedType.IUnknown)] object source,
                              IFilter intermediate, IFilter renderer);
        }

        [ComImport, Guid("56A868B1-0AD4-11CE-B03A-0020AF0BA770"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
        private interface IControl
        {
            void Run();
            void Pause();
            void Stop();
        }

        [ComImport, Guid("6B652FFF-11FE-4FCE-92AD-0266B5D7C78F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IGrabber
        {
            void SetOneShot(int enabled);
            void SetMediaType([In] ref MediaType type);
            void GetConnectedMediaType(out MediaType type);
            void SetBufferSamples(int enabled);
            void GetCurrentBuffer();
            void GetCurrentSample();
            void SetCallback(IFrameCallback callback, int method);
        }

    }
        [ComVisible(true), Guid("0579154A-2B53-4994-B0D0-E773148EFF85"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public interface IFrameCallback
        {
            [PreserveSig] int SampleCB(double time, IntPtr sample);
            [PreserveSig] int BufferCB(double time, IntPtr data, int length);
        }
}
