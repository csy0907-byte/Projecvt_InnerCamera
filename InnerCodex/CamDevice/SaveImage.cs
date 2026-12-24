using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

namespace InnerCodex
{
    internal sealed partial class CamDevice
    {
        // 主畫面與歷史查詢共用執行檔旁的 Images 目錄，避免受程式啟動位置影響。
        internal static readonly string ImageRoot =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        public static Task<string> SavePngAsync(Image image)
        {
            return SavePngAsync(image, DateTime.Now);
        }

        internal static Task<string> SavePngAsync(Image image, DateTime capturedAt)
        {
            if (image == null) throw new ArgumentNullException("image");
            // 以同一個取像時間產生各層目錄和檔名，避免跨整點時放錯資料夾。例如 2026-12/2026-12-26/2026-12-26-14/2026-12-26-141528.png。
            string timestamp = capturedAt.ToString("yyyy-MM-dd-HHmmss", CultureInfo.InvariantCulture);
            string folder = Path.Combine(ImageRoot, timestamp.Substring(0, 7),
                timestamp.Substring(0, 10), timestamp.Substring(0, 13));
            // 在 UI 執行緒複製原始畫格，避免預覽更新時釋放正在編碼的影像。
            var snapshot = (Image)image.Clone();
            return Task.Run(() =>
            {
                using (snapshot)
                {
                    Directory.CreateDirectory(folder);
                    int sequence = 0;
                    // 完整寫入後才改名。另一個程式若搶先使用同號，就接續下一號。
                    string temp = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
                    try
                    {
                        snapshot.Save(temp, ImageFormat.Png);
                        while (true)
                        {
                            // 同秒第一張不加尾碼，重名時依序使用 _001、_002。
                            string suffix = sequence == 0 ? "" : "_" + sequence.ToString("D3", CultureInfo.InvariantCulture);
                            string file = timestamp + suffix + ".png";
                            string target = Path.Combine(folder, file);
                            try
                            {
                                File.Move(temp, target);
                                return target;
                            }
                            catch (IOException) when (File.Exists(target)) { sequence++; }
                        }
                    }
                    finally
                    {
                        if (File.Exists(temp)) File.Delete(temp);
                    }
                }
            });
        }
    }
}
