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
        public static Task<string> SavePngAsync(Image image)
        {
            if (image == null) throw new ArgumentNullException("image");
            string prefix = DateTime.Now.ToString("yyyyMMdd_", CultureInfo.InvariantCulture);
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

            // 在 UI 執行緒複製原始畫格，避免預覽更新時釋放正在編碼的影像。
            var snapshot = (Image)image.Clone();
            return Task.Run(() =>
            {
                using (snapshot)
                {
                    Directory.CreateDirectory(folder);
                    int highest = 0;
                    foreach (string path in Directory.EnumerateFiles(folder, prefix + "*.png"))
                    {
                        int number;
                        string suffix = Path.GetFileNameWithoutExtension(path).Substring(prefix.Length);
                        if (int.TryParse(suffix, NumberStyles.None, CultureInfo.InvariantCulture, out number))
                            highest = Math.Max(highest, number);
                    }

                    // 完整寫入後才改名。另一個程式若搶先使用同號，就接續下一號。
                    string temp = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
                    try
                    {
                        snapshot.Save(temp, ImageFormat.Png);
                        while (true)
                        {
                            highest = checked(highest + 1);
                            string file = prefix + highest.ToString("D4", CultureInfo.InvariantCulture) + ".png";
                            string target = Path.Combine(folder, file);
                            try
                            {
                                File.Move(temp, target);
                                return target;
                            }
                            catch (IOException) when (File.Exists(target)) { }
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
