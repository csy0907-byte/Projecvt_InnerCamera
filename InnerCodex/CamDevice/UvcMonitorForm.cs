using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InnerCodex
{
    internal sealed class UvcMonitorForm : Form
    {
        private readonly string id;
        private readonly Button pause = new Button { Text = "暫停監測", AutoSize = true };
        private readonly Button baseline = new Button { Text = "重設基準", AutoSize = true };
        private readonly Button mark = new Button { Text = "記錄狀態", AutoSize = true };
        private readonly Button export = new Button { Text = "匯出 CSV", AutoSize = true };
        private readonly ComboBox state = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 145 };
        private readonly Label status = new Label { AutoSize = true, Margin = new Padding(4, 8, 0, 4) };
        private readonly DataGridView grid = new DataGridView
        {
            Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            ReadOnly = true, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None, AllowUserToResizeRows = false
        };
        private readonly Queue<string> history = new Queue<string>();
        private readonly int[] changes = new int[UvcMonitor.Count];
        private string[] reference, previous;
        private bool reset = true, closing, truncated;
        private string pending;
        private CancellationTokenSource session;

        internal UvcMonitorForm(CamDevice camera)
        {
            id = camera.MonikerId;
            Text = "USB 唯讀監測　｜　" + camera.Name;
            Font = new Font("Microsoft JhengHei UI", 10);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(930, 680);
            MinimumSize = new Size(740, 450);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(10) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var tools = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            state.Items.AddRange(new object[] { "0° 前視 LED 開", "0° 前視 LED 關", "90° 側視 LED 開", "90° 側視 LED 關" });
            state.SelectedIndex = 0;
            tools.Controls.AddRange(new Control[] { pause, baseline, state, mark, export });
            layout.Controls.Add(tools, 0, 0);
            layout.Controls.Add(new Label { AutoSize = true, Padding = new Padding(0, 4, 0, 8),
                Text = "先在主機上切換，待畫面穩定後選擇實際狀態並按「記錄狀態」。橘色表示與基準不同，綠色表示已恢復。" }, 0, 1);
            layout.Controls.Add(grid, 0, 2);
            layout.Controls.Add(status, 0, 3);
            Controls.Add(layout);
            string[] titles = { "編號", "基準值 (HEX)", "目前值 (HEX)", "與基準比較", "變化次數", "最後變化" };
            int[] weights = { 55, 205, 205, 110, 86, 112 };
            for (int i = 0; i < titles.Length; i++)
            {
                var column = new DataGridViewTextBoxColumn { HeaderText = titles[i], FillWeight = weights[i],
                    SortMode = DataGridViewColumnSortMode.NotSortable };
                grid.Columns.Add(column);
            }
            for (int i = 1; i <= UvcMonitor.Count; i++) grid.Rows.Add(i);
            grid.ClearSelection();
            pause.Click += delegate { if (session == null) StartMonitoring(); else RequestStop(); };
            baseline.Click += delegate { reset = true; UpdateButtons(); };
            mark.Click += delegate { pending = state.Text; UpdateButtons(); };
            export.Click += Export;
            Shown += delegate { StartMonitoring(); };
            FormClosing += delegate(object sender, FormClosingEventArgs e)
            {
                if (session == null) return;
                closing = true;
                e.Cancel = true;
                RequestStop();
            };
        }

        private void UpdateButtons()
        {
            bool running = session != null && !session.IsCancellationRequested;
            pause.Enabled = running || session == null;
            pause.Text = session == null ? "繼續監測" : "暫停監測";
            baseline.Enabled = mark.Enabled = state.Enabled = running && !reset && pending == null;
            export.Enabled = history.Count > 0;
        }

        // 通知背景工作停止，讓讀取流程自行結束並釋放裝置後再關閉視窗。
        private void RequestStop()
        {
            session.Cancel();
            UpdateButtons();
        }

        // 背景執行緒依序讀取控制項，再交由表單執行緒更新畫面。每輪結束後等待 500 毫秒，可提前取消。
        private async void StartMonitoring()
        {
            if (session != null || closing) return;
            session = new CancellationTokenSource();
            var token = session.Token;
            status.Text = "正在讀取 USB 控制項…";
            UpdateButtons();
            try
            {
                await Task.Run(() =>
                {
                    using (var monitor = new UvcMonitor(id))
                    {
                        do
                        {
                            var values = monitor.Read(token);
                            token.ThrowIfCancellationRequested();
                            Invoke(new Action(() => ApplySample(values, DateTime.Now)));
                        } while (!token.WaitHandle.WaitOne(500));
                    }
                }, token);
                status.Text = "監測已暫停，保留基準和紀錄。";
            }
            catch (OperationCanceledException) { status.Text = "監測已暫停，保留基準和紀錄。"; }
            catch (Exception ex) { status.Text = "監測中止：" + ex.GetBaseException().Message; }
            finally
            {
                session.Dispose();
                session = null;
                pending = null;
                UpdateButtons();
                if (closing) Close();
            }
        }

        // reference 用於比對基準，previous 用於計算前後兩次讀值的變化次數。回到基準仍保留變化紀錄。
        private void ApplySample(string[] values, DateTime now)
        {
            int valid = 0, different = 0;
            foreach (string value in values) if (!value.StartsWith("!")) valid++;
            if (valid == 0) throw new InvalidOperationException("全部讀取失敗，請檢查 USB 連線。" + values[0]);
            if (reset)
            {
                reference = values;
                previous = values;
                Array.Clear(changes, 0, changes.Length);
            }
            string time = now.ToString("HH:mm:ss.fff");
            for (int i = 0; i < values.Length; i++)
            {
                var row = grid.Rows[i];
                string value = values[i];
                bool ok = !value.StartsWith("!");
                bool comparable = ok && !reference[i].StartsWith("!");
                bool changed = previous[i] != value;
                bool differs = comparable && reference[i] != value;
                if (differs) different++;
                if (reset) row.Cells[5].Value = "";
                if (changed && ok && !previous[i].StartsWith("!"))
                {
                    changes[i]++;
                    row.Cells[5].Value = time;
                }
                string result = !ok ? "讀取失敗" : !comparable ? "缺基準" : differs ? "不同" :
                    changes[i] > 0 ? "已恢復" : "相同";
                if (reset || changed)
                {
                    row.Cells[1].Value = reference[i];
                    row.Cells[2].Value = value;
                    row.Cells[3].Value = result;
                    row.Cells[4].Value = changes[i];
                    row.DefaultCellStyle.BackColor = !comparable ? Color.MistyRose : differs ?
                        Color.PeachPuff : changes[i] > 0 ? Color.Honeydew : Color.White;
                }
                // 重設基準或手動標記時記錄全部控制項。平時只記錄有變動的項目，最多保留最近 50,000 筆。
                if (reset || changed || pending != null)
                {
                    if (history.Count >= 50000) { history.Dequeue(); truncated = true; }
                    history.Enqueue(string.Join(",", now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                        reset ? "基準" : pending ?? "自動", i + 1, reference[i], previous[i], value, result, changes[i]));
                }
            }
            if (pending != null) Text = "USB 唯讀監測　｜　已記錄 " + pending + "　" + time;
            previous = values;
            reset = false;
            pending = null;
            status.Text = string.Format("{0}　讀取成功 {1}/{2}　與基準不同 {3} 項　{4}紀錄 {5} 筆",
                time, valid, values.Length, different, truncated ? "保留最近 " : "", history.Count);
            UpdateButtons();
        }

        // 匯出目前記憶體內的監測紀錄，以含 BOM 的 UTF-8 儲存，方便 Excel 顯示中文。
        private void Export(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog { Filter = "CSV 檔案|*.csv",
                FileName = DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_USB.csv" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                    {
                        writer.WriteLine("時間,主機狀態,控制項,基準HEX,上次HEX,目前HEX,比較,變化次數");
                        foreach (string line in history) writer.WriteLine(line);
                    }
                }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, "匯出失敗"); }
            }
        }
    }
}
