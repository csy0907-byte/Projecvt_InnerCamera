using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace InnerCodex
{
    public partial class Form1 : Form
    {
        // 主畫面的事件由 Form1.Designer.cs 綁定。在設計畫面雙擊按鈕即可開啟對應的 Click 方法。
        public Form1()
        {
            InitializeComponent();
            lbl_SaveStatus.Text = "影像目錄　" + DisplayPath(CamDevice.ImageRoot);
            foreach (var button in new[] { btn_GrabStart, btn_GrabEnd, btn_Save, btn_UsbMonitor, btn_LightTurn })
                StyleButton(button);
        }

        // 手動重新列舉攝影機，與 USB 插拔後的自動更新共用同一套流程。
        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            RefreshCameraList();
        }

        // 等插拔通知穩定後再查詢。RefreshCameraList 會先停止計時器，避免持續輪詢。
        private void deviceChange_Tick(object sender, EventArgs e)
        {
            RefreshCameraList();
        }

        // 存圖完成後只提示一次。保留檔名與路徑，讓使用者仍可確認上一張存在哪裡。
        private void saveFlash_Tick(object sender, EventArgs e)
        {
            saveFlash.Stop();
            lbl_SaveStatus.BackColor = Color.Transparent;
            lbl_SaveStatus.ForeColor = Color.FromArgb(28, 48, 68);
        }

        // 即使外部直接呼叫 Dispose，也要歸還相機並釋放最後顯示的影像。
        private void Form1_Disposed(object sender, EventArgs e)
        {
            loaded = false;
            if (session != null) session.RequestStop();
            if (Pic_Image.Image != null) Pic_Image.Image.Dispose();
        }

        private void Button_EnabledChanged(object sender, EventArgs e)
        {
            StyleButton((Button)sender);
        }

        // 開始取像是主要操作。按鈕停用時一律改用灰色，避免誤判為可操作。
        private void StyleButton(Button button)
        {
            bool primary = button == btn_GrabStart;
            button.BackColor = !button.Enabled ? Color.FromArgb(234, 239, 244) :
                primary ? Color.FromArgb(0, 102, 153) : Color.White;
            button.ForeColor = !button.Enabled ? Color.SlateGray :
                primary ? Color.White : Color.FromArgb(28, 48, 68);
            button.FlatAppearance.BorderColor = !button.Enabled ? Color.FromArgb(220, 226, 232) :
                primary ? button.BackColor : Color.FromArgb(175, 192, 206);
        }

        // 保留上次選取的裝置識別碼，USB 拔除後仍用它辨識重新接上的相機。
        private string preferredId;
        private bool refreshing;
        private bool loaded;
        private Color statusColor = Color.Gray;
        private string deviceError;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            loaded = true;
            RefreshCameraList();
        }

        // 等 Windows 完成裝置列舉後再更新，合併同一次插拔的多筆通知。
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            const int WM_DEVICECHANGE = 0x0219;
            if (loaded && !IsDisposed && !Disposing && m.Msg == WM_DEVICECHANGE &&
                (m.WParam.ToInt32() == 7 || m.WParam.ToInt32() == 0x8000 || m.WParam.ToInt32() == 0x8004))
            {
                deviceChange.Stop();
                deviceChange.Start();
            }
        }

        private void RefreshCameraList()
        {
            deviceChange.Stop();
            try { ApplyDevices(CamDevice.GetDevices()); }
            catch (InvalidOperationException ex)
            {
                ApplyDevices(new CamDevice[0]);
                deviceError = ex.Message;
                UpdateDeviceStatus();
            }
        }

        // 依裝置識別碼恢復選取，避免 USB 插拔改變清單順序後開錯鏡頭。
        private void ApplyDevices(CamDevice[] cameras)
        {
            int index = Array.FindIndex(cameras, c => !String.IsNullOrEmpty(c.MonikerId) &&
                String.Equals(c.MonikerId, preferredId, StringComparison.OrdinalIgnoreCase));
            if (index < 0 && activeCamera != null) StopPreview();
            // 只有第一次選擇才自動優先選用 X600 PLUS。原相機離線時不自動切到筆電鏡頭。
            if (index < 0 && preferredId == null)
            {
                index = Array.FindIndex(cameras, c => UvcMonitor.Matches(c.MonikerId));
                if (index < 0) index = Array.FindIndex(cameras, c => !String.IsNullOrEmpty(c.MonikerId));
            }

            // 清空與重建清單也會觸發選取事件，暫時忽略以免覆寫原本的識別碼。
            refreshing = true;
            lst_Device.BeginUpdate();
            try
            {
                lst_Device.Items.Clear();
                lst_Device.Items.AddRange(cameras);
                lst_Device.SelectedIndex = index;
                if (index >= 0) preferredId = cameras[index].MonikerId;
            }
            finally { lst_Device.EndUpdate(); refreshing = false; }
            deviceError = null;
            UpdateDeviceStatus();
        }

        private void lst_Device_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (refreshing) return;
            var camera = lst_Device.SelectedItem as CamDevice;
            if (camera != null) preferredId = camera.MonikerId;
            deviceError = null;
            UpdateDeviceStatus();
        }

        private void lbl_StatusLight_Paint(object sender, PaintEventArgs e)
        {
            int diameter = Math.Min(lbl_StatusLight.Width, lbl_StatusLight.Height) * 3 / 5;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(statusColor))
                e.Graphics.FillEllipse(brush, (lbl_StatusLight.Width - diameter) / 2,
                    (lbl_StatusLight.Height - diameter) / 2, diameter, diameter);
        }

        // 燈號、提示文字及按鈕可用狀態統一在這裡更新。紅燈優先表示離線或錯誤，黃燈表示取像中，綠燈表示待命。
        private void UpdateDeviceStatus()
        {
            var selected = lst_Device.SelectedItem as CamDevice;
            bool running = activeCamera != null;
            bool available = selected != null && !String.IsNullOrEmpty(selected.MonikerId);
            bool warning = !available || deviceError != null;
            lst_Device.Enabled = !running && lst_Device.Items.Count > 0;
            btn_GrabStart.Enabled = session == null && available;
            btn_GrabEnd.Enabled = running;
            btn_UsbMonitor.Enabled = (!running || Pic_Image.Image != null) && available && UvcMonitor.Matches(selected.MonikerId);
            lbl_DeviceStatus.Text = warning ? (deviceError != null ? "裝置異常" :
                lst_Device.Items.Count == 0 ? "沒有裝置" : "未連接") : running ? "使用中" : "待命";
            statusColor = warning ? Color.FromArgb(255, 76, 83) :
                running ? Color.FromArgb(255, 211, 35) : Color.FromArgb(44, 215, 127);
            lbl_StatusLight.Invalidate();
            lbl_DeviceHint.ForeColor = warning ? Color.Firebrick : Color.FromArgb(32, 65, 89);
            if (warning)
                lbl_DeviceHint.Text = deviceError ?? (lst_Device.Items.Count == 0 ?
                    "未偵測到攝影機，請檢查 USB 連線。" : "原裝置已離線或無法使用，請重新連接或選擇其他攝影機。");
            else
                lbl_DeviceHint.Text = selected.Name + Environment.NewLine +
                    (running ? "正在取像" : "已選取，可開始取像");
            if (running && !warning && Pic_Image.Image == null)
            {
                lbl_DeviceStatus.Text = "連線中";
                lbl_DeviceHint.Text = selected.Name + Environment.NewLine + "等待第一張影像…";
            }
            if (!running && session != null && !warning)
            {
                lbl_DeviceStatus.Text = "停止中";
                lbl_DeviceHint.Text = "等待相機釋放…";
                statusColor = Color.Gold;
            }
            UpdateImageInfo();
        }

        private void UpdateImageInfo()
        {
            var image = Pic_Image.Image;
            lbl_NoImage.Text = image == null ? (activeCamera == null ? "尚未取像" : "正在等待影像…") :
                (activeCamera == null ? "已停止取像，保留最後畫面" : "即時影像") +
                "     " + image.Width + " × " + image.Height;
        }

        private readonly System.Diagnostics.Stopwatch lastFrame = new System.Diagnostics.Stopwatch();
        private CamDevice activeCamera;

        private CaptureSession session;

        // 先啟動計時，再由背景執行緒開啟相機。驅動程式等待期間仍能操作主畫面。
        private void btn_GrabStart_Click(object sender, EventArgs e)
        {
            var selected = lst_Device.SelectedItem as CamDevice;
            if (selected == null || session != null) return;
            deviceError = null;
            ReplaceImage(null);
            lastFrame.Restart();
            session = new CaptureSession(selected);
            activeCamera = selected;
            preview.Start();
            UpdateDeviceStatus();
        }

        private void preview_Tick(object sender, EventArgs e)
        {
            if (session == null) return;
            if (session.Finished)
            {
                if (activeCamera != null) deviceError = session.Error ?? "攝影機已停止。";
                session = null;
                activeCamera = null;
                preview.Stop();
                lastFrame.Reset();
                UpdateDeviceStatus();
                return;
            }
            if (activeCamera == null)
            {
                if (lastFrame.Elapsed.TotalSeconds > 5 && deviceError == null)
                {
                    deviceError = "驅動程式尚未釋放相機，請重新插拔 USB。";
                    UpdateDeviceStatus();
                }
                return;
            }

            var image = session.TakeFrame();
            if (image != null)
            {
                bool first = Pic_Image.Image == null;
                ReplaceImage(image);
                lastFrame.Restart();
                if (first) UpdateDeviceStatus();
                return;
            }

            // 首次連線包含兩次各 5 秒的等待及格式協商。逾時後不與卡住的驅動程式重複連線。
            bool connecting = Pic_Image.Image == null;
            if (lastFrame.Elapsed.TotalSeconds > (connecting ? 15 : 8))
            {
                deviceError = (connecting ? "連線逾時：" + session.Stage : "8 秒未收到影像") +
                    "。請檢查 USB 連線。";
                StopPreview();
            }
        }

        // PictureBox 不會自動釋放被換下的影像。先換圖，再釋放舊圖，避免連續預覽耗盡記憶體。
        private void ReplaceImage(System.Drawing.Image image)
        {
            var old = Pic_Image.Image;
            Pic_Image.Image = image;
            btn_Save.Enabled = image != null && !saving;
            if (image == null || old == null || old.Size != image.Size) UpdateImageInfo();
            if (old != null) old.Dispose();
        }

        // 停止取像但保留最後一幀，使用者仍可按「儲存影像」。
        private void btn_GrabEnd_Click(object sender, EventArgs e)
        {
            StopPreview();
        }

        private void StopPreview()
        {
            if (session != null)
            {
                session.RequestStop();
                lastFrame.Restart();
            }
            activeCamera = null;
            UpdateDeviceStatus();
        }

        private UvcMonitorForm monitorWindow;

        // 同一時間只開啟一個 USB 監測視窗，僅接受符合 X600 PLUS 識別碼的裝置。
        private void btn_UsbMonitor_Click(object sender, EventArgs e)
        {
            if (monitorWindow != null && !monitorWindow.IsDisposed)
            {
                monitorWindow.WindowState = FormWindowState.Normal;
                monitorWindow.Activate();
                return;
            }
            var camera = lst_Device.SelectedItem as CamDevice;
            if (camera == null || !UvcMonitor.Matches(camera.MonikerId))
            {
                MessageBox.Show(this, "請先選擇 X600 PLUS（Videoscope-V8 HD）。");
                return;
            }
            monitorWindow = new UvcMonitorForm(camera);
            monitorWindow.Show(this);
        }

        private History historyWindow;

        // 首次開啟歷史查詢，之後再次點擊就更新清單並將既有視窗帶到前方。
        private void btn_History_Click(object sender, EventArgs e)
        {
            if (historyWindow == null || historyWindow.IsDisposed)
            {
                historyWindow = new History();
                historyWindow.Show(this);
                return;
            }
            if (historyWindow.WindowState == FormWindowState.Minimized)
                historyWindow.WindowState = FormWindowState.Normal;
            historyWindow.RefreshHistory();
            historyWindow.Activate();
        }

        // 僅縮短主畫面顯示的路徑，存檔與歷史查詢仍使用完整路徑。
        private static string DisplayPath(string path)
        {
            string root = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            return path.StartsWith(root, StringComparison.OrdinalIgnoreCase)
                ? Path.Combine(".", path.Substring(root.Length))
                : path;
        }

        private bool spaceHeld;

        // 表單先接收空白鍵，避免觸發目前有焦點的按鈕（例如停止取像）。
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space || e.Modifiers != Keys.None) return;
            e.Handled = true;
            if (spaceHeld) return;
            spaceHeld = true;

            // 每次按下只存一張。沿用儲存按鈕的檔名規則、閃爍提示及歷史更新。
            if (activeCamera != null && preview.Enabled && Pic_Image.Image != null && !saving)
                btn_Save.PerformClick();
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 只攔截字元，保留 KeyUp，才能在放開按鍵後再次取像。
            if (e.KeyChar == ' ' && spaceHeld) e.Handled = true;
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space || !spaceHeld) return;
            spaceHeld = false;
            e.Handled = true;
        }

        private void Form1_Deactivate(object sender, EventArgs e)
        {
            // 切換到其他視窗後可能收不到放鍵事件。
            spaceHeld = false;
        }

        private bool saving;
        private bool closeAfterSave;

        // 儲存按下按鈕當下的原始畫格。寫檔期間停用按鈕，避免重複送出。
        private async void btn_Save_Click_1(object sender, EventArgs e)
        {
            if (saving || Pic_Image.Image == null) return;
            saving = true;
            btn_Save.Enabled = false;
            try
            {
                // 檔名與年月、日期、小時目錄由 CamDevice/SaveImage.cs 決定。成功寫入後才閃示檔名並更新歷史清單。
                string path = await CamDevice.SavePngAsync(Pic_Image.Image);
                saveFlash.Stop();
                lbl_SaveStatus.Text = "已儲存　" + Path.GetFileName(path) + "　　" + DisplayPath(Path.GetDirectoryName(path));
                lbl_SaveStatus.BackColor = Color.FromArgb(255, 225, 99);
                lbl_SaveStatus.ForeColor = Color.Black;
                saveFlash.Start();
                if (historyWindow != null && !historyWindow.IsDisposed)
                    historyWindow.RefreshHistory(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "儲存影像失敗：" + ex.Message, "InnerCodex",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                saving = false;
                btn_Save.Enabled = Pic_Image.Image != null;
                if (closeAfterSave) Close();
            }
        }

        // 關閉時若仍在寫入 PNG，先取消這次關閉，等存圖事件的 finally 再呼叫 Close。
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel) return;
            StopPreview();
            if (saving)
            {
                closeAfterSave = true;
                e.Cancel = true;
                Enabled = false;
            }
        }

    }
}


