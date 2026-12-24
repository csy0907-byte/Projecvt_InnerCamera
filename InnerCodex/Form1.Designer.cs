namespace InnerCodex
{
    partial class Form1
    {
        private System.Windows.Forms.Timer deviceChange;
        private System.Windows.Forms.Timer preview;
        private System.Windows.Forms.Timer saveFlash;
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.deviceChange = new System.Windows.Forms.Timer(this.components);
            this.preview = new System.Windows.Forms.Timer(this.components);
            this.saveFlash = new System.Windows.Forms.Timer(this.components);
            this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.layoutHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.lbl_StatusLight = new System.Windows.Forms.Label();
            this.lbl_DeviceStatus = new System.Windows.Forms.Label();
            this.layoutBody = new System.Windows.Forms.TableLayoutPanel();
            this.layoutImage = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_Image = new System.Windows.Forms.Label();
            this.Pic_Image = new System.Windows.Forms.PictureBox();
            this.lbl_NoImage = new System.Windows.Forms.Label();
            this.layoutTools = new System.Windows.Forms.TableLayoutPanel();
            this.layoutDevices = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_Device = new System.Windows.Forms.Label();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.lst_Device = new System.Windows.Forms.ListBox();
            this.lbl_DeviceHint = new System.Windows.Forms.Label();
            this.lbl_Actions = new System.Windows.Forms.Label();
            this.layoutCapture = new System.Windows.Forms.TableLayoutPanel();
            this.btn_GrabStart = new System.Windows.Forms.Button();
            this.btn_GrabEnd = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.lbl_Tools = new System.Windows.Forms.Label();
            this.btn_History = new System.Windows.Forms.Button();
            this.layoutUsb = new System.Windows.Forms.TableLayoutPanel();
            this.btn_UsbMonitor = new System.Windows.Forms.Button();
            this.btn_LightTurn = new System.Windows.Forms.Button();
            this.lbl_SaveStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.layoutMain.SuspendLayout();
            this.layoutHeader.SuspendLayout();
            this.layoutBody.SuspendLayout();
            this.layoutImage.SuspendLayout();
            this.layoutTools.SuspendLayout();
            this.layoutDevices.SuspendLayout();
            this.layoutCapture.SuspendLayout();
            this.layoutUsb.SuspendLayout();
            // layoutMain
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Margin = new System.Windows.Forms.Padding(0);
            this.layoutMain.TabIndex = 1;
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.RowCount = 3;
            this.Controls.Add(this.layoutMain);
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            // layoutHeader
            this.layoutHeader.Name = "layoutHeader";
            this.layoutHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutHeader.Margin = new System.Windows.Forms.Padding(0);
            this.layoutHeader.TabIndex = 2;
            this.layoutHeader.ColumnCount = 3;
            this.layoutHeader.RowCount = 1;
            this.layoutHeader.BackColor = System.Drawing.Color.FromArgb(21, 42, 64);
            this.layoutHeader.Padding = new System.Windows.Forms.Padding(20, 0, 10, 0);
            this.layoutMain.Controls.Add(this.layoutHeader, 0, 0);
            this.layoutHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.layoutHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.layoutHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            // lbl_Title
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Title.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Title.TabIndex = 3;
            this.lbl_Title.Text = "PMC_U    管內檢測";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Title.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.ForeColor = System.Drawing.Color.White;
            this.lbl_Title.AutoEllipsis = true;
            this.layoutHeader.Controls.Add(this.lbl_Title, 0, 0);
            // lbl_StatusLight
            this.lbl_StatusLight.Name = "lbl_StatusLight";
            this.lbl_StatusLight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_StatusLight.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_StatusLight.TabIndex = 4;
            this.lbl_StatusLight.Text = "";
            this.lbl_StatusLight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_StatusLight.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular);
            this.lbl_StatusLight.ForeColor = System.Drawing.Color.White;
            this.lbl_StatusLight.AutoEllipsis = true;
            this.layoutHeader.Controls.Add(this.lbl_StatusLight, 1, 0);
            // lbl_DeviceStatus
            this.lbl_DeviceStatus.Name = "lbl_DeviceStatus";
            this.lbl_DeviceStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_DeviceStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_DeviceStatus.TabIndex = 5;
            this.lbl_DeviceStatus.Text = "檢查裝置中";
            this.lbl_DeviceStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_DeviceStatus.Font = new System.Drawing.Font("微軟正黑體", 15F, System.Drawing.FontStyle.Bold);
            this.lbl_DeviceStatus.ForeColor = System.Drawing.Color.White;
            this.lbl_DeviceStatus.AutoEllipsis = true;
            this.layoutHeader.Controls.Add(this.lbl_DeviceStatus, 2, 0);
            // layoutBody
            this.layoutBody.Name = "layoutBody";
            this.layoutBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutBody.Margin = new System.Windows.Forms.Padding(0);
            this.layoutBody.TabIndex = 6;
            this.layoutBody.ColumnCount = 2;
            this.layoutBody.RowCount = 1;
            this.layoutBody.Padding = new System.Windows.Forms.Padding(16, 12, 16, 0);
            this.layoutMain.Controls.Add(this.layoutBody, 0, 1);
            this.layoutBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.layoutBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // layoutImage
            this.layoutImage.Name = "layoutImage";
            this.layoutImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutImage.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.layoutImage.TabIndex = 7;
            this.layoutImage.ColumnCount = 1;
            this.layoutImage.RowCount = 3;
            this.layoutBody.Controls.Add(this.layoutImage, 0, 0);
            this.layoutImage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.layoutImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            // lbl_Image
            this.lbl_Image.Name = "lbl_Image";
            this.lbl_Image.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Image.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Image.TabIndex = 8;
            this.lbl_Image.Text = "影像預覽";
            this.lbl_Image.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Image.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Image.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.lbl_Image.AutoEllipsis = true;
            this.layoutImage.Controls.Add(this.lbl_Image, 0, 0);
            // Pic_Image
            this.Pic_Image.Name = "Pic_Image";
            this.Pic_Image.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Pic_Image.Margin = new System.Windows.Forms.Padding(0);
            this.Pic_Image.TabIndex = 9;
            this.Pic_Image.BackColor = System.Drawing.Color.FromArgb(17, 23, 30);
            this.Pic_Image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pic_Image.TabStop = false;
            this.layoutImage.Controls.Add(this.Pic_Image, 0, 1);
            // lbl_NoImage
            this.lbl_NoImage.Name = "lbl_NoImage";
            this.lbl_NoImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_NoImage.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_NoImage.TabIndex = 10;
            this.lbl_NoImage.Text = "尚未取像";
            this.lbl_NoImage.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Regular);
            this.lbl_NoImage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_NoImage.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.lbl_NoImage.AutoEllipsis = true;
            this.layoutImage.Controls.Add(this.lbl_NoImage, 0, 2);
            // layoutTools
            this.layoutTools.Name = "layoutTools";
            this.layoutTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutTools.Margin = new System.Windows.Forms.Padding(0);
            this.layoutTools.TabIndex = 11;
            this.layoutTools.ColumnCount = 1;
            this.layoutTools.RowCount = 9;
            this.layoutTools.BackColor = System.Drawing.Color.White;
            this.layoutTools.Padding = new System.Windows.Forms.Padding(12, 4, 12, 12);
            this.layoutBody.Controls.Add(this.layoutTools, 1, 0);
            this.layoutTools.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            // layoutDevices
            this.layoutDevices.Name = "layoutDevices";
            this.layoutDevices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutDevices.Margin = new System.Windows.Forms.Padding(0);
            this.layoutDevices.TabIndex = 12;
            this.layoutDevices.ColumnCount = 2;
            this.layoutDevices.RowCount = 1;
            this.layoutTools.Controls.Add(this.layoutDevices, 0, 0);
            this.layoutDevices.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutDevices.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.layoutDevices.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // lbl_Device
            this.lbl_Device.Name = "lbl_Device";
            this.lbl_Device.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Device.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Device.TabIndex = 13;
            this.lbl_Device.Text = "攝影機";
            this.lbl_Device.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Device.Font = new System.Drawing.Font("微軟正黑體", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Device.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.lbl_Device.AutoEllipsis = true;
            this.layoutDevices.Controls.Add(this.lbl_Device, 0, 0);
            // btn_Refresh
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_Refresh.TabIndex = 14;
            this.btn_Refresh.Text = "重新整理";
            this.btn_Refresh.Font = new System.Drawing.Font("微軟正黑體", 10F, System.Drawing.FontStyle.Regular);
            this.btn_Refresh.BackColor = System.Drawing.Color.White;
            this.btn_Refresh.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.btn_Refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Refresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 192, 206);
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.layoutDevices.Controls.Add(this.btn_Refresh, 1, 0);
            // lst_Device
            this.lst_Device.Name = "lst_Device";
            this.lst_Device.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lst_Device.Margin = new System.Windows.Forms.Padding(4);
            this.lst_Device.TabIndex = 15;
            this.lst_Device.IntegralHeight = false;
            this.lst_Device.HorizontalScrollbar = true;
            this.lst_Device.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular);
            this.lst_Device.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.layoutTools.Controls.Add(this.lst_Device, 0, 1);
            // lbl_DeviceHint
            this.lbl_DeviceHint.Name = "lbl_DeviceHint";
            this.lbl_DeviceHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_DeviceHint.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_DeviceHint.TabIndex = 16;
            this.lbl_DeviceHint.Text = "";
            this.lbl_DeviceHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_DeviceHint.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_DeviceHint.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.lbl_DeviceHint.AutoEllipsis = true;
            this.lbl_DeviceHint.Padding = new System.Windows.Forms.Padding(4);
            this.layoutTools.Controls.Add(this.lbl_DeviceHint, 0, 2);
            // lbl_Actions
            this.lbl_Actions.Name = "lbl_Actions";
            this.lbl_Actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Actions.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Actions.TabIndex = 17;
            this.lbl_Actions.Text = "影像操作";
            this.lbl_Actions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Actions.Font = new System.Drawing.Font("微軟正黑體", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Actions.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.lbl_Actions.AutoEllipsis = true;
            this.layoutTools.Controls.Add(this.lbl_Actions, 0, 3);
            // layoutCapture
            this.layoutCapture.Name = "layoutCapture";
            this.layoutCapture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutCapture.Margin = new System.Windows.Forms.Padding(0);
            this.layoutCapture.TabIndex = 18;
            this.layoutCapture.ColumnCount = 2;
            this.layoutCapture.RowCount = 1;
            this.layoutTools.Controls.Add(this.layoutCapture, 0, 4);
            this.layoutCapture.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutCapture.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutCapture.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // btn_GrabStart
            this.btn_GrabStart.Name = "btn_GrabStart";
            this.btn_GrabStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_GrabStart.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_GrabStart.TabIndex = 19;
            this.btn_GrabStart.Text = "開始取像";
            this.btn_GrabStart.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_GrabStart.BackColor = System.Drawing.Color.FromArgb(0, 102, 153);
            this.btn_GrabStart.ForeColor = System.Drawing.Color.White;
            this.btn_GrabStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GrabStart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 102, 153);
            this.btn_GrabStart.UseVisualStyleBackColor = false;
            this.btn_GrabStart.Enabled = false;
            this.layoutCapture.Controls.Add(this.btn_GrabStart, 0, 0);
            // btn_GrabEnd
            this.btn_GrabEnd.Name = "btn_GrabEnd";
            this.btn_GrabEnd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_GrabEnd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_GrabEnd.TabIndex = 20;
            this.btn_GrabEnd.Text = "停止取像";
            this.btn_GrabEnd.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_GrabEnd.BackColor = System.Drawing.Color.White;
            this.btn_GrabEnd.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.btn_GrabEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GrabEnd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 192, 206);
            this.btn_GrabEnd.UseVisualStyleBackColor = false;
            this.btn_GrabEnd.Enabled = false;
            this.layoutCapture.Controls.Add(this.btn_GrabEnd, 1, 0);
            // btn_Save
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Save.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_Save.TabIndex = 21;
            this.btn_Save.Text = "儲存影像";
            this.btn_Save.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Save.BackColor = System.Drawing.Color.White;
            this.btn_Save.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 192, 206);
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Enabled = false;
            this.layoutTools.Controls.Add(this.btn_Save, 0, 5);
            // lbl_Tools
            this.lbl_Tools.Name = "lbl_Tools";
            this.lbl_Tools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Tools.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Tools.TabIndex = 22;
            this.lbl_Tools.Text = "查詢與工具";
            this.lbl_Tools.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Tools.Font = new System.Drawing.Font("微軟正黑體", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Tools.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.lbl_Tools.AutoEllipsis = true;
            this.layoutTools.Controls.Add(this.lbl_Tools, 0, 6);
            // btn_History
            this.btn_History.Name = "btn_History";
            this.btn_History.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_History.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_History.TabIndex = 23;
            this.btn_History.Text = "歷史查詢";
            this.btn_History.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_History.BackColor = System.Drawing.Color.White;
            this.btn_History.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.btn_History.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_History.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 192, 206);
            this.btn_History.UseVisualStyleBackColor = false;
            this.layoutTools.Controls.Add(this.btn_History, 0, 7);
            // layoutUsb
            this.layoutUsb.Name = "layoutUsb";
            this.layoutUsb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutUsb.Margin = new System.Windows.Forms.Padding(0);
            this.layoutUsb.TabIndex = 24;
            this.layoutUsb.ColumnCount = 2;
            this.layoutUsb.RowCount = 1;
            this.layoutTools.Controls.Add(this.layoutUsb, 0, 8);
            this.layoutUsb.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutUsb.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutUsb.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // btn_UsbMonitor
            this.btn_UsbMonitor.Name = "btn_UsbMonitor";
            this.btn_UsbMonitor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_UsbMonitor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_UsbMonitor.TabIndex = 25;
            this.btn_UsbMonitor.Text = "USB 監測";
            this.btn_UsbMonitor.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_UsbMonitor.BackColor = System.Drawing.Color.White;
            this.btn_UsbMonitor.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.btn_UsbMonitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UsbMonitor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 192, 206);
            this.btn_UsbMonitor.UseVisualStyleBackColor = false;
            this.layoutUsb.Controls.Add(this.btn_UsbMonitor, 0, 0);
            // btn_LightTurn
            this.btn_LightTurn.Name = "btn_LightTurn";
            this.btn_LightTurn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_LightTurn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_LightTurn.TabIndex = 26;
            this.btn_LightTurn.Text = "光源控制";
            this.btn_LightTurn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_LightTurn.BackColor = System.Drawing.Color.White;
            this.btn_LightTurn.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.btn_LightTurn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LightTurn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(175, 192, 206);
            this.btn_LightTurn.UseVisualStyleBackColor = false;
            this.btn_LightTurn.Enabled = false;
            this.layoutUsb.Controls.Add(this.btn_LightTurn, 1, 0);
            // lbl_SaveStatus
            this.lbl_SaveStatus.Name = "lbl_SaveStatus";
            this.lbl_SaveStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_SaveStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_SaveStatus.TabIndex = 27;
            this.lbl_SaveStatus.Text = "";
            this.lbl_SaveStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_SaveStatus.Font = new System.Drawing.Font("微軟正黑體", 10F, System.Drawing.FontStyle.Regular);
            this.lbl_SaveStatus.ForeColor = System.Drawing.Color.FromArgb(28, 48, 68);
            this.lbl_SaveStatus.AutoEllipsis = true;
            this.lbl_SaveStatus.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.layoutMain.Controls.Add(this.lbl_SaveStatus, 0, 2);
            this.deviceChange.Interval = 650;
            this.deviceChange.Tick += new System.EventHandler(this.deviceChange_Tick);
            this.preview.Interval = 33;
            this.preview.Tick += new System.EventHandler(this.preview_Tick);
            this.saveFlash.Interval = 850;
            this.saveFlash.Tick += new System.EventHandler(this.saveFlash_Tick);
            this.btn_GrabStart.Click += new System.EventHandler(this.btn_GrabStart_Click);
            this.btn_GrabEnd.Click += new System.EventHandler(this.btn_GrabEnd_Click);
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click_1);
            this.btn_UsbMonitor.Click += new System.EventHandler(this.btn_UsbMonitor_Click);
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            this.btn_GrabStart.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            this.btn_GrabEnd.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            this.btn_Save.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            this.btn_UsbMonitor.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            this.btn_LightTurn.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            this.lst_Device.SelectedIndexChanged += new System.EventHandler(this.lst_Device_SelectedIndexChanged);
            this.lbl_StatusLight.Paint += new System.Windows.Forms.PaintEventHandler(this.lbl_StatusLight_Paint);
            this.Disposed += new System.EventHandler(this.Form1_Disposed);
            this.btn_History.Click += new System.EventHandler(this.btn_History_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(239, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 760);
            this.MinimumSize = new System.Drawing.Size(870, 680);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PMC_U 管內檢測";
            this.Name = "Form1";
            this.layoutUsb.ResumeLayout(false);
            this.layoutCapture.ResumeLayout(false);
            this.layoutDevices.ResumeLayout(false);
            this.layoutTools.ResumeLayout(false);
            this.layoutImage.ResumeLayout(false);
            this.layoutBody.ResumeLayout(false);
            this.layoutHeader.ResumeLayout(false);
            this.layoutMain.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutMain;
        private System.Windows.Forms.TableLayoutPanel layoutHeader;
        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Label lbl_StatusLight;
        private System.Windows.Forms.Label lbl_DeviceStatus;
        private System.Windows.Forms.TableLayoutPanel layoutBody;
        private System.Windows.Forms.TableLayoutPanel layoutImage;
        private System.Windows.Forms.Label lbl_Image;
        private System.Windows.Forms.PictureBox Pic_Image;
        private System.Windows.Forms.Label lbl_NoImage;
        private System.Windows.Forms.TableLayoutPanel layoutTools;
        private System.Windows.Forms.TableLayoutPanel layoutDevices;
        private System.Windows.Forms.Label lbl_Device;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.ListBox lst_Device;
        private System.Windows.Forms.Label lbl_DeviceHint;
        private System.Windows.Forms.Label lbl_Actions;
        private System.Windows.Forms.TableLayoutPanel layoutCapture;
        private System.Windows.Forms.Button btn_GrabStart;
        private System.Windows.Forms.Button btn_GrabEnd;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Label lbl_Tools;
        private System.Windows.Forms.Button btn_History;
        private System.Windows.Forms.TableLayoutPanel layoutUsb;
        private System.Windows.Forms.Button btn_UsbMonitor;
        private System.Windows.Forms.Button btn_LightTurn;
        private System.Windows.Forms.Label lbl_SaveStatus;
    }
}

