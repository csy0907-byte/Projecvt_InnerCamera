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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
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
            this.layoutMain.SuspendLayout();
            this.layoutHeader.SuspendLayout();
            this.layoutBody.SuspendLayout();
            this.layoutImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Image)).BeginInit();
            this.layoutTools.SuspendLayout();
            this.layoutDevices.SuspendLayout();
            this.layoutCapture.SuspendLayout();
            this.layoutUsb.SuspendLayout();
            this.SuspendLayout();
            // 
            // deviceChange
            // 
            this.deviceChange.Interval = 650;
            this.deviceChange.Tick += new System.EventHandler(this.deviceChange_Tick);
            // 
            // preview
            // 
            this.preview.Interval = 33;
            this.preview.Tick += new System.EventHandler(this.preview_Tick);
            // 
            // saveFlash
            // 
            this.saveFlash.Interval = 850;
            this.saveFlash.Tick += new System.EventHandler(this.saveFlash_Tick);
            // 
            // layoutMain
            // 
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Controls.Add(this.layoutHeader, 0, 0);
            this.layoutMain.Controls.Add(this.layoutBody, 0, 1);
            this.layoutMain.Controls.Add(this.lbl_SaveStatus, 0, 2);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(0, 0);
            this.layoutMain.Margin = new System.Windows.Forms.Padding(0);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 3;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 99F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 63F));
            this.layoutMain.Size = new System.Drawing.Size(1800, 1140);
            this.layoutMain.TabIndex = 1;
            // 
            // layoutHeader
            // 
            this.layoutHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(42)))), ((int)(((byte)(64)))));
            this.layoutHeader.ColumnCount = 3;
            this.layoutHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 69F));
            this.layoutHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 225F));
            this.layoutHeader.Controls.Add(this.lbl_Title, 0, 0);
            this.layoutHeader.Controls.Add(this.lbl_StatusLight, 1, 0);
            this.layoutHeader.Controls.Add(this.lbl_DeviceStatus, 2, 0);
            this.layoutHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutHeader.Location = new System.Drawing.Point(0, 0);
            this.layoutHeader.Margin = new System.Windows.Forms.Padding(0);
            this.layoutHeader.Name = "layoutHeader";
            this.layoutHeader.Padding = new System.Windows.Forms.Padding(30, 0, 15, 0);
            this.layoutHeader.RowCount = 1;
            this.layoutHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.layoutHeader.Size = new System.Drawing.Size(1800, 99);
            this.layoutHeader.TabIndex = 2;
            // 
            // lbl_Title
            // 
            this.lbl_Title.AutoEllipsis = true;
            this.lbl_Title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Title.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.ForeColor = System.Drawing.Color.White;
            this.lbl_Title.Location = new System.Drawing.Point(30, 0);
            this.lbl_Title.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(1461, 150);
            this.lbl_Title.TabIndex = 3;
            this.lbl_Title.Text = "PMC_U    管內檢測";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_StatusLight
            // 
            this.lbl_StatusLight.AutoEllipsis = true;
            this.lbl_StatusLight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_StatusLight.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.lbl_StatusLight.ForeColor = System.Drawing.Color.White;
            this.lbl_StatusLight.Location = new System.Drawing.Point(1491, 0);
            this.lbl_StatusLight.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_StatusLight.Name = "lbl_StatusLight";
            this.lbl_StatusLight.Size = new System.Drawing.Size(69, 150);
            this.lbl_StatusLight.TabIndex = 4;
            this.lbl_StatusLight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_StatusLight.Paint += new System.Windows.Forms.PaintEventHandler(this.lbl_StatusLight_Paint);
            // 
            // lbl_DeviceStatus
            // 
            this.lbl_DeviceStatus.AutoEllipsis = true;
            this.lbl_DeviceStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_DeviceStatus.Font = new System.Drawing.Font("微軟正黑體", 15F, System.Drawing.FontStyle.Bold);
            this.lbl_DeviceStatus.ForeColor = System.Drawing.Color.White;
            this.lbl_DeviceStatus.Location = new System.Drawing.Point(1560, 0);
            this.lbl_DeviceStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_DeviceStatus.Name = "lbl_DeviceStatus";
            this.lbl_DeviceStatus.Size = new System.Drawing.Size(225, 150);
            this.lbl_DeviceStatus.TabIndex = 5;
            this.lbl_DeviceStatus.Text = "檢查裝置中";
            this.lbl_DeviceStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // layoutBody
            // 
            this.layoutBody.ColumnCount = 2;
            this.layoutBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 492F));
            this.layoutBody.Controls.Add(this.layoutImage, 0, 0);
            this.layoutBody.Controls.Add(this.layoutTools, 1, 0);
            this.layoutBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutBody.Location = new System.Drawing.Point(0, 99);
            this.layoutBody.Margin = new System.Windows.Forms.Padding(0);
            this.layoutBody.Name = "layoutBody";
            this.layoutBody.Padding = new System.Windows.Forms.Padding(24, 18, 24, 0);
            this.layoutBody.RowCount = 1;
            this.layoutBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutBody.Size = new System.Drawing.Size(1800, 978);
            this.layoutBody.TabIndex = 6;
            // 
            // layoutImage
            // 
            this.layoutImage.ColumnCount = 1;
            this.layoutImage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutImage.Controls.Add(this.lbl_Image, 0, 0);
            this.layoutImage.Controls.Add(this.Pic_Image, 0, 1);
            this.layoutImage.Controls.Add(this.lbl_NoImage, 0, 2);
            this.layoutImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutImage.Location = new System.Drawing.Point(24, 18);
            this.layoutImage.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.layoutImage.Name = "layoutImage";
            this.layoutImage.RowCount = 3;
            this.layoutImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.layoutImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 63F));
            this.layoutImage.Size = new System.Drawing.Size(1236, 960);
            this.layoutImage.TabIndex = 7;
            // 
            // lbl_Image
            // 
            this.lbl_Image.AutoEllipsis = true;
            this.lbl_Image.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Image.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Image.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.lbl_Image.Location = new System.Drawing.Point(0, 0);
            this.lbl_Image.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Image.Name = "lbl_Image";
            this.lbl_Image.Size = new System.Drawing.Size(1236, 72);
            this.lbl_Image.TabIndex = 8;
            this.lbl_Image.Text = "影像預覽";
            this.lbl_Image.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Pic_Image
            // 
            this.Pic_Image.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(23)))), ((int)(((byte)(30)))));
            this.Pic_Image.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Pic_Image.Location = new System.Drawing.Point(0, 72);
            this.Pic_Image.Margin = new System.Windows.Forms.Padding(0);
            this.Pic_Image.Name = "Pic_Image";
            this.Pic_Image.Size = new System.Drawing.Size(1236, 825);
            this.Pic_Image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pic_Image.TabIndex = 9;
            this.Pic_Image.TabStop = false;
            // 
            // lbl_NoImage
            // 
            this.lbl_NoImage.AutoEllipsis = true;
            this.lbl_NoImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_NoImage.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.lbl_NoImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.lbl_NoImage.Location = new System.Drawing.Point(0, 897);
            this.lbl_NoImage.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_NoImage.Name = "lbl_NoImage";
            this.lbl_NoImage.Size = new System.Drawing.Size(1236, 63);
            this.lbl_NoImage.TabIndex = 10;
            this.lbl_NoImage.Text = "尚未取像";
            this.lbl_NoImage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // layoutTools
            // 
            this.layoutTools.BackColor = System.Drawing.Color.White;
            this.layoutTools.ColumnCount = 1;
            this.layoutTools.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutTools.Controls.Add(this.layoutDevices, 0, 0);
            this.layoutTools.Controls.Add(this.lst_Device, 0, 1);
            this.layoutTools.Controls.Add(this.lbl_DeviceHint, 0, 2);
            this.layoutTools.Controls.Add(this.lbl_Actions, 0, 3);
            this.layoutTools.Controls.Add(this.layoutCapture, 0, 4);
            this.layoutTools.Controls.Add(this.btn_Save, 0, 5);
            this.layoutTools.Controls.Add(this.lbl_Tools, 0, 6);
            this.layoutTools.Controls.Add(this.btn_History, 0, 7);
            this.layoutTools.Controls.Add(this.layoutUsb, 0, 8);
            this.layoutTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutTools.Location = new System.Drawing.Point(1284, 18);
            this.layoutTools.Margin = new System.Windows.Forms.Padding(0);
            this.layoutTools.Name = "layoutTools";
            this.layoutTools.Padding = new System.Windows.Forms.Padding(18, 6, 18, 18);
            this.layoutTools.RowCount = 9;
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 69F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 57F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 57F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 87F));
            this.layoutTools.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 87F));
            this.layoutTools.Size = new System.Drawing.Size(492, 960);
            this.layoutTools.TabIndex = 11;
            // 
            // layoutDevices
            // 
            this.layoutDevices.ColumnCount = 2;
            this.layoutDevices.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutDevices.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 159F));
            this.layoutDevices.Controls.Add(this.lbl_Device, 0, 0);
            this.layoutDevices.Controls.Add(this.btn_Refresh, 1, 0);
            this.layoutDevices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutDevices.Location = new System.Drawing.Point(18, 6);
            this.layoutDevices.Margin = new System.Windows.Forms.Padding(0);
            this.layoutDevices.Name = "layoutDevices";
            this.layoutDevices.RowCount = 1;
            this.layoutDevices.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutDevices.Size = new System.Drawing.Size(456, 69);
            this.layoutDevices.TabIndex = 12;
            // 
            // lbl_Device
            // 
            this.lbl_Device.AutoEllipsis = true;
            this.lbl_Device.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Device.Font = new System.Drawing.Font("微軟正黑體", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Device.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.lbl_Device.Location = new System.Drawing.Point(0, 0);
            this.lbl_Device.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Device.Name = "lbl_Device";
            this.lbl_Device.Size = new System.Drawing.Size(297, 69);
            this.lbl_Device.TabIndex = 13;
            this.lbl_Device.Text = "攝影機";
            this.lbl_Device.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.Color.White;
            this.btn_Refresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Refresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(192)))), ((int)(((byte)(206)))));
            this.btn_Refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Refresh.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.btn_Refresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.btn_Refresh.Location = new System.Drawing.Point(303, 8);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(147, 53);
            this.btn_Refresh.TabIndex = 14;
            this.btn_Refresh.Text = "重新整理";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // lst_Device
            // 
            this.lst_Device.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lst_Device.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lst_Device.Font = new System.Drawing.Font("微軟正黑體", 12F);
            this.lst_Device.HorizontalScrollbar = true;
            this.lst_Device.IntegralHeight = false;
            this.lst_Device.ItemHeight = 30;
            this.lst_Device.Location = new System.Drawing.Point(24, 81);
            this.lst_Device.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lst_Device.Name = "lst_Device";
            this.lst_Device.Size = new System.Drawing.Size(444, 273);
            this.lst_Device.TabIndex = 15;
            this.lst_Device.SelectedIndexChanged += new System.EventHandler(this.lst_Device_SelectedIndexChanged);
            // 
            // lbl_DeviceHint
            // 
            this.lbl_DeviceHint.AutoEllipsis = true;
            this.lbl_DeviceHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_DeviceHint.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_DeviceHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.lbl_DeviceHint.Location = new System.Drawing.Point(18, 360);
            this.lbl_DeviceHint.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_DeviceHint.Name = "lbl_DeviceHint";
            this.lbl_DeviceHint.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lbl_DeviceHint.Size = new System.Drawing.Size(456, 114);
            this.lbl_DeviceHint.TabIndex = 16;
            this.lbl_DeviceHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Actions
            // 
            this.lbl_Actions.AutoEllipsis = true;
            this.lbl_Actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Actions.Font = new System.Drawing.Font("微軟正黑體", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Actions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.lbl_Actions.Location = new System.Drawing.Point(18, 474);
            this.lbl_Actions.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Actions.Name = "lbl_Actions";
            this.lbl_Actions.Size = new System.Drawing.Size(456, 57);
            this.lbl_Actions.TabIndex = 17;
            this.lbl_Actions.Text = "影像操作";
            this.lbl_Actions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // layoutCapture
            // 
            this.layoutCapture.ColumnCount = 2;
            this.layoutCapture.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutCapture.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutCapture.Controls.Add(this.btn_GrabStart, 0, 0);
            this.layoutCapture.Controls.Add(this.btn_GrabEnd, 1, 0);
            this.layoutCapture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutCapture.Location = new System.Drawing.Point(18, 531);
            this.layoutCapture.Margin = new System.Windows.Forms.Padding(0);
            this.layoutCapture.Name = "layoutCapture";
            this.layoutCapture.RowCount = 1;
            this.layoutCapture.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutCapture.Size = new System.Drawing.Size(456, 90);
            this.layoutCapture.TabIndex = 18;
            // 
            // btn_GrabStart
            // 
            this.btn_GrabStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(153)))));
            this.btn_GrabStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_GrabStart.Enabled = false;
            this.btn_GrabStart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(153)))));
            this.btn_GrabStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GrabStart.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_GrabStart.ForeColor = System.Drawing.Color.White;
            this.btn_GrabStart.Location = new System.Drawing.Point(6, 8);
            this.btn_GrabStart.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.btn_GrabStart.Name = "btn_GrabStart";
            this.btn_GrabStart.Size = new System.Drawing.Size(216, 74);
            this.btn_GrabStart.TabIndex = 19;
            this.btn_GrabStart.Text = "開始取像";
            this.btn_GrabStart.UseVisualStyleBackColor = false;
            this.btn_GrabStart.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            this.btn_GrabStart.Click += new System.EventHandler(this.btn_GrabStart_Click);
            // 
            // btn_GrabEnd
            // 
            this.btn_GrabEnd.BackColor = System.Drawing.Color.White;
            this.btn_GrabEnd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_GrabEnd.Enabled = false;
            this.btn_GrabEnd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(192)))), ((int)(((byte)(206)))));
            this.btn_GrabEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GrabEnd.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_GrabEnd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.btn_GrabEnd.Location = new System.Drawing.Point(234, 8);
            this.btn_GrabEnd.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.btn_GrabEnd.Name = "btn_GrabEnd";
            this.btn_GrabEnd.Size = new System.Drawing.Size(216, 74);
            this.btn_GrabEnd.TabIndex = 20;
            this.btn_GrabEnd.Text = "停止取像";
            this.btn_GrabEnd.UseVisualStyleBackColor = false;
            this.btn_GrabEnd.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            this.btn_GrabEnd.Click += new System.EventHandler(this.btn_GrabEnd_Click);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.White;
            this.btn_Save.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Save.Enabled = false;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(192)))), ((int)(((byte)(206)))));
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.btn_Save.Location = new System.Drawing.Point(24, 629);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(444, 74);
            this.btn_Save.TabIndex = 21;
            this.btn_Save.Text = "儲存影像（空白鍵）";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click_1);
            // 
            // lbl_Tools
            // 
            this.lbl_Tools.AutoEllipsis = true;
            this.lbl_Tools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Tools.Font = new System.Drawing.Font("微軟正黑體", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Tools.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.lbl_Tools.Location = new System.Drawing.Point(18, 711);
            this.lbl_Tools.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Tools.Name = "lbl_Tools";
            this.lbl_Tools.Size = new System.Drawing.Size(456, 57);
            this.lbl_Tools.TabIndex = 22;
            this.lbl_Tools.Text = "查詢與工具";
            this.lbl_Tools.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_History
            // 
            this.btn_History.BackColor = System.Drawing.Color.White;
            this.btn_History.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_History.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(192)))), ((int)(((byte)(206)))));
            this.btn_History.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_History.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_History.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.btn_History.Location = new System.Drawing.Point(24, 776);
            this.btn_History.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.btn_History.Name = "btn_History";
            this.btn_History.Size = new System.Drawing.Size(444, 71);
            this.btn_History.TabIndex = 23;
            this.btn_History.Text = "歷史查詢";
            this.btn_History.UseVisualStyleBackColor = false;
            this.btn_History.Click += new System.EventHandler(this.btn_History_Click);
            // 
            // layoutUsb
            // 
            this.layoutUsb.ColumnCount = 2;
            this.layoutUsb.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutUsb.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutUsb.Controls.Add(this.btn_UsbMonitor, 0, 0);
            this.layoutUsb.Controls.Add(this.btn_LightTurn, 1, 0);
            this.layoutUsb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutUsb.Location = new System.Drawing.Point(18, 855);
            this.layoutUsb.Margin = new System.Windows.Forms.Padding(0);
            this.layoutUsb.Name = "layoutUsb";
            this.layoutUsb.RowCount = 1;
            this.layoutUsb.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutUsb.Size = new System.Drawing.Size(456, 87);
            this.layoutUsb.TabIndex = 24;
            // 
            // btn_UsbMonitor
            // 
            this.btn_UsbMonitor.BackColor = System.Drawing.Color.White;
            this.btn_UsbMonitor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_UsbMonitor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(192)))), ((int)(((byte)(206)))));
            this.btn_UsbMonitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UsbMonitor.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_UsbMonitor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.btn_UsbMonitor.Location = new System.Drawing.Point(6, 8);
            this.btn_UsbMonitor.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.btn_UsbMonitor.Name = "btn_UsbMonitor";
            this.btn_UsbMonitor.Size = new System.Drawing.Size(216, 71);
            this.btn_UsbMonitor.TabIndex = 25;
            this.btn_UsbMonitor.Text = "USB 監測";
            this.btn_UsbMonitor.UseVisualStyleBackColor = false;
            this.btn_UsbMonitor.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            this.btn_UsbMonitor.Click += new System.EventHandler(this.btn_UsbMonitor_Click);
            // 
            // btn_LightTurn
            // 
            this.btn_LightTurn.BackColor = System.Drawing.Color.White;
            this.btn_LightTurn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_LightTurn.Enabled = false;
            this.btn_LightTurn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(192)))), ((int)(((byte)(206)))));
            this.btn_LightTurn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LightTurn.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold);
            this.btn_LightTurn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.btn_LightTurn.Location = new System.Drawing.Point(234, 8);
            this.btn_LightTurn.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.btn_LightTurn.Name = "btn_LightTurn";
            this.btn_LightTurn.Size = new System.Drawing.Size(216, 71);
            this.btn_LightTurn.TabIndex = 26;
            this.btn_LightTurn.Text = "光源控制";
            this.btn_LightTurn.UseVisualStyleBackColor = false;
            this.btn_LightTurn.EnabledChanged += new System.EventHandler(this.Button_EnabledChanged);
            // 
            // lbl_SaveStatus
            // 
            this.lbl_SaveStatus.AutoEllipsis = true;
            this.lbl_SaveStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_SaveStatus.Font = new System.Drawing.Font("微軟正黑體", 10F);
            this.lbl_SaveStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(48)))), ((int)(((byte)(68)))));
            this.lbl_SaveStatus.Location = new System.Drawing.Point(0, 1077);
            this.lbl_SaveStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_SaveStatus.Name = "lbl_SaveStatus";
            this.lbl_SaveStatus.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.lbl_SaveStatus.Size = new System.Drawing.Size(1800, 63);
            this.lbl_SaveStatus.TabIndex = 27;
            this.lbl_SaveStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1800, 1140);
            this.Controls.Add(this.layoutMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1294, 992);
            this.KeyPreview = true;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            this.Deactivate += new System.EventHandler(this.Form1_Deactivate);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PMC_U 管內檢測";
            this.Disposed += new System.EventHandler(this.Form1_Disposed);
            this.layoutMain.ResumeLayout(false);
            this.layoutHeader.ResumeLayout(false);
            this.layoutBody.ResumeLayout(false);
            this.layoutImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Image)).EndInit();
            this.layoutTools.ResumeLayout(false);
            this.layoutDevices.ResumeLayout(false);
            this.layoutCapture.ResumeLayout(false);
            this.layoutUsb.ResumeLayout(false);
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

