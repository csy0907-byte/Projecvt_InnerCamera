using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace InnerCodex
{
    // 同一個 CamDevice 類別分成三份檔案。本檔列舉裝置，Capture.cs 處理取像，SaveImage.cs 處理 PNG 儲存。
    internal sealed partial class CamDevice
    {
        public string Name { get; private set; }
        public string MonikerId { get; private set; }

        private CamDevice(IMoniker camera)
        {
            Name = ReadCameraName(camera);
            // 同名攝影機可透過 DirectShow 的識別字串區分。
            string id;
            try
            {
                camera.GetDisplayName(null, null, out id);
                MonikerId = id;
            }
            catch (COMException)
            {
                // 即使驅動程式未提供識別字串，仍保留裝置名稱。
                MonikerId = null;
            }
        }

        // ListBox 顯示名稱，但選取項目仍是完整的 CamDevice 物件。
        public override string ToString()
        {
            return Name;
        }

        // 完成列舉並釋放 COM 資源後，才將清單交給表單。
        public static CamDevice[] GetDevices()
        {
            var list = new List<CamDevice>();
            var systemDeviceEnum = new Guid("62BE5D10-60EB-11D0-BD3B-00A0C911CE86");
            var videoInput = new Guid("860BB310-5D01-11D0-BD3B-00A0C911CE86");
            ICreateDevEnum devices = null;
            IEnumMoniker cameras = null;
            try
            {
                devices = (ICreateDevEnum)Activator.CreateInstance(
                    Type.GetTypeFromCLSID(systemDeviceEnum, true));
                int result = devices.CreateClassEnumerator(ref videoInput, out cameras, 0);
                Marshal.ThrowExceptionForHR(result);
                if (result == 1) return list.ToArray();

                var current = new IMoniker[1];
                while ((result = cameras.Next(1, current, IntPtr.Zero)) == 0)
                {
                    try
                    {
                        list.Add(new CamDevice(current[0]));
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(current[0]);
                    }
                }
                Marshal.ThrowExceptionForHR(result);
                return list.ToArray();
            }
            catch (COMException ex)
            {
                throw new InvalidOperationException("無法取得攝影機清單：" + ex.Message, ex);
            }
            finally
            {
                if (cameras != null) Marshal.ReleaseComObject(cameras);
                if (devices != null) Marshal.ReleaseComObject(devices);
            }
        }

        // 從 DirectShow 的屬性集合讀取 FriendlyName，單一裝置讀取失敗時仍可繼續列舉其他相機。
        private static string ReadCameraName(IMoniker camera)
        {
            Guid id = typeof(IPropertyBag).GUID;
            object storage = null;
            try
            {
                camera.BindToStorage(null, null, ref id, out storage);
                object name;
                ((IPropertyBag)storage).Read("FriendlyName", out name, IntPtr.Zero);
                return name as string ?? "未命名攝影機";
            }
            catch (COMException)
            {
                return "無法讀取攝影機名稱";
            }
            finally
            {
                if (storage != null) Marshal.ReleaseComObject(storage);
            }
        }

        [ComImport, Guid("29840822-5B84-11D0-BD3B-00A0C911CE86"),
         InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ICreateDevEnum
        {
            [PreserveSig]
            int CreateClassEnumerator(ref Guid category, out IEnumMoniker cameras, int flags);
        }

        [ComImport, Guid("55272A00-42CB-11CE-8135-00AA004BB851"),
         InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPropertyBag
        {
            void Read([MarshalAs(UnmanagedType.LPWStr)] string key,
                [MarshalAs(UnmanagedType.Struct)] out object value, IntPtr errorLog);
        }
    }
}
