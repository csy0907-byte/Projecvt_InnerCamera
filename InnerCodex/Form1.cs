using System;
using System.Windows.Forms;

namespace InnerCodex
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Pic_Image.SizeMode = PictureBoxSizeMode.Zoom;
            btn_GrabStart.Click += btn_GrabStart_Click;
            btn_GrabEnd.Click += btn_GrabEnd_Click;
            btn_Save.Click += btn_Save_Click;
            btn_UsbMonitor.Click += OpenUsbMonitor;
            preview.Tick += PreviewTick;
            Disposed += delegate
            {
                preview.Dispose();
                if (activeCamera != null) activeCamera.Dispose();
                if (Pic_Image.Image != null) Pic_Image.Image.Dispose();
            };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            lst_Device.HorizontalScrollbar = true;
            RefreshCameraList();
            SetCaptureState(false);
        }

        private void RefreshCameraList()
        {
            lst_Device.Items.Clear();
            lst_Device.Enabled = false;
            try
            {
                CamDevice[] cameras = CamDevice.GetDevices();
                if (cameras.Length == 0)
                {
                    lst_Device.Items.Add("未偵測到攝影機");
                    return;
                }

                lst_Device.Items.AddRange(cameras);
                lst_Device.Enabled = true;
                lst_Device.SelectedIndex = 0;
            }
            catch (InvalidOperationException ex)
            {
                lst_Device.Items.Add(ex.Message);
            }
        }

        private readonly Timer preview = new Timer { Interval = 33 };
        private readonly System.Diagnostics.Stopwatch lastFrame = new System.Diagnostics.Stopwatch();
        private CamDevice activeCamera;

        private void SetCaptureState(bool running)
        {
            lst_Device.Enabled = !running && lst_Device.SelectedItem is CamDevice;
            btn_GrabStart.Enabled = lst_Device.Enabled;
            btn_GrabEnd.Enabled = running;
        }

        private void btn_GrabStart_Click(object sender, EventArgs e)
        {
            var selected = lst_Device.SelectedItem as CamDevice;
            if (selected == null || activeCamera != null) return;
            try
            {
                activeCamera = selected;
                SetCaptureState(true);
                ReplaceImage(null);
                selected.Start();
                lastFrame.Restart();
                preview.Start();
            }
            catch (Exception ex)
            {
                StopPreview();
                MessageBox.Show(this, "無法啟動攝影機，請確認裝置已連接且未被占用。\n" + ex.Message);
            }
        }

        private void PreviewTick(object sender, EventArgs e)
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
                MessageBox.Show(this, "超過 8 秒未收到影像，請檢查攝影機連線。");
            }
        }

        private void ReplaceImage(System.Drawing.Image image)
        {
            var old = Pic_Image.Image;
            Pic_Image.Image = image;
            btn_Save.Enabled = image != null && !saving;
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
            SetCaptureState(false);
        }

        private UvcMonitorForm monitorWindow;

        private void OpenUsbMonitor(object sender, EventArgs e)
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

        private bool saving;
        private bool closeAfterSave;

        private async void btn_Save_Click(object sender, EventArgs e)
        {
            if (saving || Pic_Image.Image == null) return;
            saving = true;
            btn_Save.Enabled = false;
            try
            {
                string path = await CamDevice.SavePngAsync(Pic_Image.Image);
                Text = "InnerCodex　已儲存 " + path;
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

        private void btn_UsbMonitor_Click(object sender, EventArgs e)
        {

        }

        private void btn_LightTurn_Click(object sender, EventArgs e)
        {

        }
    }
}
