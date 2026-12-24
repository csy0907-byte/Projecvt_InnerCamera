using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace InnerCodex
{
    public partial class History : Form
    {
        private const string Legacy = "舊版影像";
        // 順序對應 LoadFrom 的層級：0 年月、1 日期、2 小時、3 檔案。第 4 層只更新預覽。
        private readonly ListBox[] lists;
        // 重建清單時會連帶觸發選取事件，這個旗標可避免重複載入。
        private bool updating;
        private string currentFile;

        public History()
        {
            InitializeComponent();
            lists = new[] { lst_Month, lst_Day, lst_Hour, lst_File };
            foreach (ListBox list in lists)
            {
                // 字型由設計工具的 Font 屬性決定，列高隨字型同步調整。
                UpdateItemHeight(list);
            }
        }

        private static void UpdateItemHeight(ListBox list)
        {
            list.ItemHeight = Math.Max(22, list.Font.Height + 4);
            list.Invalidate();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshHistory();
        }

        public void RefreshHistory()
        {
            LoadFrom(0);
        }

        // 主畫面存圖後，依實際路徑選到新檔。自訂檔名或前置 A 可能改變排序，不能只選第一筆。
        internal void RefreshHistory(string savedPath)
        {
            LoadFrom(0, Path.GetFileName(savedPath), 0, savedPath);
        }

        private void List_FontChanged(object sender, EventArgs e)
        {
            UpdateItemHeight((ListBox)sender);
        }

        // 只接受符合日期格式且屬於上一層的目錄，例如 2026-12 下的 2026-12-26。
        private static bool IsFolder(string name, int level, string parent)
        {
            string[] formats = { "yyyy-MM", "yyyy-MM-dd", "yyyy-MM-dd-HH" };
            DateTime parsed;
            return (level == 0 || name.StartsWith(parent + "-", StringComparison.Ordinal)) &&
                DateTime.TryParseExact(name, formats[level], CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out parsed);
        }

        // 每次只讀取目前選擇的下一層，不掃描整個影像庫。
        // start 指定從哪一層重建。改名後優先選 preferredFile，刪除後改用 fallback 索引。
        private void LoadFrom(int start, string preferredFile = null, int fallback = 0, string savedPath = null)
        {
            updating = true;
            try
            {
                for (int i = start; i < lists.Length; i++) lists[i].Items.Clear();
                ShowPhoto(null);
                string path = CamDevice.ImageRoot;
                if (!Directory.Exists(path)) return;
                // 舊版 PNG 直接放在 Images 根目錄，選取「舊版影像」時跳過日期及小時清單。
                bool legacy = start > 0 && lst_Month.Text == Legacy;
                string parent = "";
                for (int i = 0; i < lists.Length; i++)
                {
                    ListBox list = lists[i];
                    if (legacy && (i == 1 || i == 2)) continue;
                    if (i >= start)
                    {
                        string[] entries;
                        if (i == 3)
                        {
                            entries = Directory.EnumerateFiles(path, "*.png")
                                .Select(Path.GetFileName).OrderByDescending(n => Path.GetFileNameWithoutExtension(n),
                                    StringComparer.Ordinal).ToArray();
                        }
                        else
                        {
                            entries = Directory.EnumerateDirectories(path).Select(Path.GetFileName)
                                .Where(n => IsFolder(n, i, parent)).OrderByDescending(n => n, StringComparer.Ordinal).ToArray();
                            if (i == 0 && Directory.EnumerateFiles(path, "*.png").Any())
                                entries = entries.Concat(new[] { Legacy }).ToArray();
                        }
                        list.Items.AddRange(entries);
                        list.HorizontalExtent = entries.Length == 0 ? 0 :
                            entries.Max(n => TextRenderer.MeasureText(n, list.Font).Width) + list.ItemHeight + 12;
                        if (entries.Length > 0)
                        {
                            string selection = i == 3 ? preferredFile : null;
                            if (savedPath != null && i < 3)
                                selection = savedPath.Substring(CamDevice.ImageRoot.Length + 1)
                                    .Split(Path.DirectorySeparatorChar)[i];
                            int match = Array.IndexOf(entries, selection);
                            list.SelectedIndex = match >= 0 ? match :
                                i == 3 ? Math.Min(Math.Max(0, fallback), entries.Length - 1) : 0;
                        }
                    }
                    if (list.SelectedIndex < 0) return;
                    parent = (string)list.SelectedItem;
                    if (i == 0 && parent == Legacy) { legacy = true; continue; }
                    path = Path.Combine(path, parent);
                }
                ShowPhoto(path);
            }
            catch (Exception ex)
            {
                lbl_FileName.Text = "讀取失敗：" + ex.Message;
            }
            finally { updating = false; }
        }

        // 先釋放舊預覽並更新操作按鈕。傳入 null 表示沒有可顯示的檔案。
        private void ShowPhoto(string path)
        {
            currentFile = path;
            btn_Delete.Enabled = btn_Rename.Enabled = btn_QuickNote.Enabled = path != null;
            bool marked = path != null && Path.GetFileName(path).StartsWith("A", StringComparison.Ordinal);
            btn_QuickNote.Text = marked ? "快速備註（取消 A）" : "快速備註（加 A）";
            btn_QuickNote.BackColor = marked ? Color.Khaki : SystemColors.Control;
            var old = Pic_Image.Image;
            Pic_Image.Image = null;
            if (old != null) old.Dispose();
            lbl_FileName.Text = "尚無影像";
            lbl_Resolution.Text = "";
            if (path == null) return;
            // 複製解碼結果，讓檔案在預覽期間也能移動或重新命名。
            using (var original = Image.FromFile(path))
            {
                Pic_Image.Image = new Bitmap(original);
                lbl_FileName.Text = Path.GetFileName(path);
                lbl_Resolution.Text = original.Width + " × " + original.Height;
            }
        }

        // 先記下待刪除的完整路徑。確認期間若選取已改變，就取消操作，避免刪到另一張圖。
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            string path = currentFile;
            if (path == null) return;
            int index = lst_File.SelectedIndex;
            if (MessageBox.Show(this, "確定將這張影像移到資源回收筒？\n\n" + Path.GetFileName(path),
                "刪除影像", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes || path != currentFile) return;
            try
            {
                RecyclePhoto(path, index);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "刪除失敗"); }
        }

        // 要求 Windows 將影像移到資源回收筒，再從原索引選取相鄰檔案。
        private void RecyclePhoto(string path, int index)
        {
            Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(path,
                Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs,
                Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin,
                Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException);
            LoadFrom(3, null, index);
        }

        // 輸入時允許省略 .png，實際改名時沿用原檔的副檔名。
        private void btn_Rename_Click(object sender, EventArgs e)
        {
            string path = currentFile;
            if (path == null) return;
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "請輸入新檔名，副檔名 .png 會自動保留。", "修改檔名",
                Path.GetFileNameWithoutExtension(path)).Trim();
            if (input.Length == 0 || currentFile != path) return;
            if (input.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                input = input.Substring(0, input.Length - 4);
            ChangeName(input);
        }

        // 以檔名最前面的單一大寫 A 當作標記。手動命名時原本就以 A 開頭的檔案也會視為已標記。
        private void btn_QuickNote_Click(object sender, EventArgs e)
        {
            if (currentFile == null) return;
            string stem = Path.GetFileNameWithoutExtension(currentFile);
            ChangeName(stem.StartsWith("A", StringComparison.Ordinal) ? stem.Substring(1) : "A" + stem);
        }

        // 修改檔名與快速備註共用此方法。只允許在原目錄內改名，遇到同名檔案不覆蓋。
        private void ChangeName(string stem)
        {
            if (String.IsNullOrWhiteSpace(stem) || stem.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                stem.EndsWith(".") || stem.EndsWith(" ") ||
                System.Text.RegularExpressions.Regex.IsMatch(stem, @"^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(\.|$)",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                MessageBox.Show(this, "請使用有效的檔案名稱，不可包含路徑或保留字。", "無效的檔名");
                return;
            }
            try
            {
                string file = stem + Path.GetExtension(currentFile);
                string target = Path.Combine(Path.GetDirectoryName(currentFile), file);
                if (target == currentFile) return;
                if (File.Exists(target) && !String.Equals(target, currentFile, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(this, "已有同名影像，原檔保留不變。\n" + file, "檔名重複");
                    return;
                }
                File.Move(currentFile, target);
                LoadFrom(3, file);
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "修改檔名失敗"); }
        }

        // 清單由程式自行繪製圖示及文字。文字使用各 ListBox 的 Font，方便在設計工具調整。
        private void DrawEntry(object sender, DrawItemEventArgs e)
        {
            var list = (ListBox)sender;
            if (e.Index < 0 || e.Index >= list.Items.Count) return;
            e.DrawBackground();
            int x = e.Bounds.Left + 6, y = e.Bounds.Top + e.Bounds.Height / 2;
            if (list == lst_File)
            {
                e.Graphics.FillRectangle(Brushes.LightSkyBlue, x, y - 8, 21, 16);
                e.Graphics.FillEllipse(Brushes.White, x + 13, y - 6, 5, 5);
                e.Graphics.FillPolygon(Brushes.SeaGreen, new[] { new Point(x, y + 8),
                    new Point(x + 8, y - 3), new Point(x + 21, y + 8) });
            }
            else
            {
                e.Graphics.FillRectangle(Brushes.DarkGoldenrod, x, y - 9, 10, 5);
                e.Graphics.FillRectangle(Brushes.Goldenrod, x, y - 6, 22, 14);
                e.Graphics.FillRectangle(Brushes.Gold, x, y - 3, 22, 11);
            }
            var area = new Rectangle(x + 29, e.Bounds.Top, e.Bounds.Width - 35, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, list.Items[e.Index].ToString(), list.Font, area,
                e.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        private void lst_Hour_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!updating) LoadFrom(3);
        }

        private void lst_Day_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!updating) LoadFrom(2);
        }

        private void lst_File_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!updating) LoadFrom(4);
        }

        private void lst_Month_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!updating) LoadFrom(1);
        }
    }
}

