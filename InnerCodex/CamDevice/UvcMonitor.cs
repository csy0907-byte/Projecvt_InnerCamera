using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace InnerCodex
{
    // 只查詢 X600 PLUS 的 UVC Extension Unit，不送出 SET。
    internal sealed class UvcMonitor : IDisposable
    {
        private static readonly Guid Extension = new Guid("63610682-5070-49ab-b8cc-b3855e8d221d");
        private static readonly Guid DeviceNode = new Guid("941c7ac0-c559-11d0-8a2b-00a0c9255ac1");
        private const int TopologyFlag = 0x10000000, Get = 1, BasicSupport = 0x200;
        internal const int Count = 31;
        private object filter;
        private readonly IKsControl control;
        private readonly int node;
        private readonly bool[] readable = new bool[Count];

        // 比對實機 USB VID 與 PID，避免把內視鏡的查詢送給其他攝影機。
        internal static bool Matches(string id)
        {
            return id != null && id.IndexOf("vid_2aad&pid_6362", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        internal UvcMonitor(string id)
        {
            if (!Matches(id)) throw new InvalidOperationException("請選擇 X600 PLUS（Videoscope-V8 HD）。");
            filter = Marshal.BindToMoniker(id);
            try
            {
                control = (IKsControl)filter;
                // 依驅動程式回報的拓撲搜尋擴充單元。Windows 節點編號與 USB 描述中的單元編號可能不同。
                var topology = (ITopology)filter;
                int count;
                topology.NumNodes(out count);
                for (node = 0; node < count; node++)
                {
                    Guid type;
                    topology.NodeType(node, out type);
                    if (type != DeviceNode) continue;
                    var flags = new byte[4];
                    bool found = false;
                    for (int i = 0; i < Count; i++)
                    {
                        int bytes;
                        // 控制項編號從 1 開始，陣列索引從 0 開始。支援讀取不代表已知道各欄位的硬體用途。
                        int hr = Query(i + 1, BasicSupport, flags, out bytes);
                        readable[i] = hr == 0 && bytes == 4 && (flags[0] & Get) != 0;
                        found |= readable[i];
                    }
                    if (found) return;
                }
                throw new InvalidOperationException("找不到可讀取的 X600 PLUS 擴充控制項。");
            }
            catch { Dispose(); throw; }
        }

        private int Query(int selector, int operation, byte[] data, out int bytes)
        {
            var request = new NodeProperty { Set = Extension, Id = selector,
                Flags = TopologyFlag | operation, Node = node };
            return control.Property(ref request, Marshal.SizeOf(typeof(NodeProperty)),
                data, data.Length, out bytes);
        }

        // 每輪依序讀取原始值，以十六進位字串呈現。以驚嘆號開頭的結果表示讀取異常，不能當作有效數值。
        internal string[] Read(CancellationToken token)
        {
            var values = new string[Count];
            var buffer = new byte[65535];
            for (int i = 0; i < Count; i++)
            {
                token.ThrowIfCancellationRequested();
                if (!readable[i]) { values[i] = "!不支援"; continue; }
                int length;
                int hr = Query(i + 1, Get, buffer, out length);
                if (hr != 0) values[i] = "!0x" + hr.ToString("X8");
                else if (length <= 0 || length > buffer.Length) values[i] = "!無資料";
                else values[i] = BitConverter.ToString(buffer, 0, length);
            }
            return values;
        }

        public void Dispose()
        {
            if (filter != null) Marshal.ReleaseComObject(filter);
            filter = null;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NodeProperty
        {
            public Guid Set;
            public int Id, Flags, Node, Reserved;
        }

        [ComImport, Guid("720D4AC0-7533-11D0-A5D6-28DB04C10000"),
         InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ITopology
        {
            void NumCategories();
            void Categories();
            void NumConnections();
            void Connection();
            void NodeName();
            void NumNodes(out int count);
            void NodeType(int id, out Guid type);
        }

        [ComImport, Guid("28F54685-06FD-11D2-B27A-00A0C9223196"),
         InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IKsControl
        {
            [PreserveSig]
            int Property(ref NodeProperty property, int size,
                [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] byte[] data,
                int length, out int returned);
        }
    }
}
