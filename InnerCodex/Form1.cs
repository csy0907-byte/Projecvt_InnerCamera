using System;
using System.Drawing;
using System.Windows.Forms;

namespace InnerCodex
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lbl_SaveStatus.Text = "影像目錄　" + CamDevice.ImageRoot;
            foreach (var button in new[] { btn_GrabStart, btn_GrabEnd, btn_Save, btn_UsbMonitor, btn_LightTurn })
                StyleButton(button);
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            RefreshCameraList();
        }

        private void deviceChange_Tick(object sender, EventArgs e)
        {
            RefreshCameraList();
        }

        private void saveFlash_Tick(object sender, EventArgs e)
        {
            saveFlash.Stop();
            lbl_SaveStatus.BackColor = Color.Transparent;
            lbl_SaveStatus.ForeColor = Color.FromArgb(28, 48, 68);
        }

        private void Form1_Disposed(object sender, EventArgs e)
        {
            loaded = false;
            if (activeCamera != null) activeCamera.Dispose();
            if (Pic_Image.Image != null) Pic_Image.Image.Dispose();
        }

        private void Button_EnabledChanged(object sender, EventArgs e)
        {
            StyleButton((Button)sender);
        }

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

        private void ApplyDevices(CamDevice[] cameras)
        {
            int index = Array.FindIndex(cameras, c => !String.IsNullOrEmpty(c.MonikerId) &&
                String.Equals(c.MonikerId, preferredId, StringComparison.OrdinalIgnoreCase));
            if (index < 0 && activeCamera != null) StopPreview();
            if (index < 0 && preferredId == null)
            {
                index = Array.FindIndex(cameras, c => UvcMonitor.Matches(c.MonikerId));
                if (index < 0) index = Array.FindIndex(cameras, c => !String.IsNullOrEmpty(c.MonikerId));
            }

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

        private void UpdateDeviceStatus()
        {
            var selected = lst_Device.SelectedItem as CamDevice;
            bool running = activeCamera != null;
            bool available = selected != null && !String.IsNullOrEmpty(selected.MonikerId);
            bool warning = !available || deviceError != null;
            lst_Device.Enabled = !running && lst_Device.Items.Count > 0;
            btn_GrabStart.Enabled = !running && available;
            btn_GrabEnd.Enabled = running;
            btn_UsbMonitor.Enabled = available && UvcMonitor.Matches(selected.MonikerId);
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

        private void btn_GrabStart_Click(object sender, EventArgs e)
        {
            var selected = lst_Device.SelectedItem as CamDevice;
            if (selected == null || activeCamera != null) return;
            try
            {
                activeCamera = selected;
                deviceError = null;
                UpdateDeviceStatus();
                ReplaceImage(null);
                selected.Start();
                lastFrame.Restart();
                preview.Start();
            }
            catch (Exception ex)
            {
                StopPreview();
                deviceError = "啟動失敗，請檢查連線或其他程式是否占用攝影機。";
                UpdateDeviceStatus();
                MessageBox.Show(this, "無法啟動攝影機，請確認裝置已連接且未被占用。\n" + ex.Message);
            }
        }

        private void preview_Tick(object sender, EventArgs e)
        {
            if (activeCamera == null) return;
            var image = activeCamera.TakeFrame();
            if (image != null)
            {
                ReplaceImage(image);
                lastFrame.Restart();
            }
            else if (lastFrame.Elapsed.TotalSeconds > 8)
            {
                StopPreview();
                RefreshCameraList();
                if (lst_Device.SelectedItem != null)
                {
                    deviceError = "超過 8 秒未收到影像，請檢查連線後再試。";
                    UpdateDeviceStatus();
                }
            }
        }

        private void ReplaceImage(System.Drawing.Image image)
        {
            var old = Pic_Image.Image;
            Pic_Image.Image = image;
            btn_Save.Enabled = image != null && !saving;
            if (image == null || old == null || old.Size != image.Size) UpdateImageInfo();
            if (old != null) old.Dispose();
        }

        private void btn_GrabEnd_Click(object sender, EventArgs e)
        {
            StopPreview();
        }

        private void StopPreview()
        {
            preview.Stop();
            lastFrame.Reset();
            if (activeCamera != null) activeCamera.Stop();
            activeCamera = null;
            UpdateDeviceStatus();
        }

        private UvcMonitorForm monitorWindow;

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

        private bool saving;
        private bool closeAfterSave;

        private async void btn_Save_Click_1(object sender, EventArgs e)
        {
            if (saving || Pic_Image.Image == null) return;
            saving = true;
            btn_Save.Enabled = false;
            try
            {
                string path = await CamDevice.SavePngAsync(Pic_Image.Image);
                saveFlash.Stop();
                lbl_SaveStatus.Text = "已儲存　" + System.IO.Path.GetFileName(path) + "　　" + System.IO.Path.GetDirectoryName(path);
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


