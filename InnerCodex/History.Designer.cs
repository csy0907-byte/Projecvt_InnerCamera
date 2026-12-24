namespace InnerCodex
{
    partial class History
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null) components.Dispose();
                if (Pic_Image != null && Pic_Image.Image != null)
                {
                    Pic_Image.Image.Dispose();
                    Pic_Image.Image = null;
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.layoutHistory = new System.Windows.Forms.TableLayoutPanel();
            this.layoutFolders = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_Month = new System.Windows.Forms.Label();
            this.lst_Month = new System.Windows.Forms.ListBox();
            this.lbl_Day = new System.Windows.Forms.Label();
            this.lst_Day = new System.Windows.Forms.ListBox();
            this.lbl_Hour = new System.Windows.Forms.Label();
            this.lst_Hour = new System.Windows.Forms.ListBox();
            this.lbl_File = new System.Windows.Forms.Label();
            this.lst_File = new System.Windows.Forms.ListBox();
            this.layoutPreview = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_Preview = new System.Windows.Forms.Label();
            this.Pic_Image = new System.Windows.Forms.PictureBox();
            this.layoutInfo = new System.Windows.Forms.TableLayoutPanel();
            this.layoutFileActions = new System.Windows.Forms.TableLayoutPanel();
            this.btn_QuickNote = new System.Windows.Forms.Button();
            this.btn_Rename = new System.Windows.Forms.Button();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.lbl_FileName = new System.Windows.Forms.Label();
            this.lbl_Resolution = new System.Windows.Forms.Label();
            this.layoutHistory.SuspendLayout();
            this.layoutFolders.SuspendLayout();
            this.layoutPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Image)).BeginInit();
            this.layoutInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // layoutHistory
            // 
            this.layoutHistory.ColumnCount = 2;
            this.layoutHistory.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.08923F));
            this.layoutHistory.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 81.91077F));
            this.layoutHistory.Controls.Add(this.layoutFolders, 0, 0);
            this.layoutHistory.Controls.Add(this.layoutPreview, 1, 0);
            this.layoutHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutHistory.Location = new System.Drawing.Point(12, 12);
            this.layoutHistory.Margin = new System.Windows.Forms.Padding(4);
            this.layoutHistory.Name = "layoutHistory";
            this.layoutHistory.RowCount = 1;
            this.layoutHistory.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutHistory.Size = new System.Drawing.Size(2062, 1202);
            this.layoutHistory.TabIndex = 1;
            // 
            // layoutFolders
            // 
            this.layoutFolders.ColumnCount = 1;
            this.layoutFolders.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutFolders.Controls.Add(this.lbl_Month, 0, 0);
            this.layoutFolders.Controls.Add(this.lst_Month, 0, 1);
            this.layoutFolders.Controls.Add(this.lbl_Day, 0, 2);
            this.layoutFolders.Controls.Add(this.lst_Day, 0, 3);
            this.layoutFolders.Controls.Add(this.lbl_Hour, 0, 4);
            this.layoutFolders.Controls.Add(this.lst_Hour, 0, 5);
            this.layoutFolders.Controls.Add(this.lbl_File, 0, 6);
            this.layoutFolders.Controls.Add(this.lst_File, 0, 7);
            this.layoutFolders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutFolders.Location = new System.Drawing.Point(4, 4);
            this.layoutFolders.Margin = new System.Windows.Forms.Padding(4);
            this.layoutFolders.Name = "layoutFolders";
            this.layoutFolders.RowCount = 8;
            this.layoutFolders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.layoutFolders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.layoutFolders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.layoutFolders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutFolders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.layoutFolders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutFolders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.layoutFolders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.layoutFolders.Size = new System.Drawing.Size(364, 1194);
            this.layoutFolders.TabIndex = 2;
            // 
            // lbl_Month
            // 
            this.lbl_Month.AutoEllipsis = true;
            this.lbl_Month.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Month.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Month.Location = new System.Drawing.Point(4, 0);
            this.lbl_Month.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Month.Name = "lbl_Month";
            this.lbl_Month.Size = new System.Drawing.Size(356, 60);
            this.lbl_Month.TabIndex = 3;
            this.lbl_Month.Text = "年月";
            this.lbl_Month.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lst_Month
            // 
            this.lst_Month.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lst_Month.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lst_Month.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lst_Month.HorizontalScrollbar = true;
            this.lst_Month.IntegralHeight = false;
            this.lst_Month.ItemHeight = 32;
            this.lst_Month.Location = new System.Drawing.Point(4, 64);
            this.lst_Month.Margin = new System.Windows.Forms.Padding(4);
            this.lst_Month.Name = "lst_Month";
            this.lst_Month.Size = new System.Drawing.Size(356, 163);
            this.lst_Month.TabIndex = 4;
            this.lst_Month.SelectedIndexChanged += new System.EventHandler(this.lst_Month_SelectedIndexChanged);
            // 
            // lbl_Day
            // 
            this.lbl_Day.AutoEllipsis = true;
            this.lbl_Day.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Day.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Day.Location = new System.Drawing.Point(4, 231);
            this.lbl_Day.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Day.Name = "lbl_Day";
            this.lbl_Day.Size = new System.Drawing.Size(356, 60);
            this.lbl_Day.TabIndex = 5;
            this.lbl_Day.Text = "日期";
            this.lbl_Day.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lst_Day
            // 
            this.lst_Day.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lst_Day.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lst_Day.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lst_Day.HorizontalScrollbar = true;
            this.lst_Day.IntegralHeight = false;
            this.lst_Day.ItemHeight = 32;
            this.lst_Day.Location = new System.Drawing.Point(4, 295);
            this.lst_Day.Margin = new System.Windows.Forms.Padding(4);
            this.lst_Day.Name = "lst_Day";
            this.lst_Day.Size = new System.Drawing.Size(356, 182);
            this.lst_Day.TabIndex = 6;
            this.lst_Day.SelectedIndexChanged += new System.EventHandler(this.lst_Day_SelectedIndexChanged);
            // 
            // lbl_Hour
            // 
            this.lbl_Hour.AutoEllipsis = true;
            this.lbl_Hour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Hour.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Hour.Location = new System.Drawing.Point(4, 481);
            this.lbl_Hour.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Hour.Name = "lbl_Hour";
            this.lbl_Hour.Size = new System.Drawing.Size(356, 60);
            this.lbl_Hour.TabIndex = 7;
            this.lbl_Hour.Text = "小時";
            this.lbl_Hour.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lst_Hour
            // 
            this.lst_Hour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lst_Hour.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lst_Hour.Font = new System.Drawing.Font("微軟正黑體", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lst_Hour.HorizontalScrollbar = true;
            this.lst_Hour.IntegralHeight = false;
            this.lst_Hour.ItemHeight = 32;
            this.lst_Hour.Location = new System.Drawing.Point(4, 545);
            this.lst_Hour.Margin = new System.Windows.Forms.Padding(4);
            this.lst_Hour.Name = "lst_Hour";
            this.lst_Hour.Size = new System.Drawing.Size(356, 182);
            this.lst_Hour.TabIndex = 8;
            this.lst_Hour.SelectedIndexChanged += new System.EventHandler(this.lst_Hour_SelectedIndexChanged);
            // 
            // lbl_File
            // 
            this.lbl_File.AutoEllipsis = true;
            this.lbl_File.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_File.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_File.Location = new System.Drawing.Point(4, 731);
            this.lbl_File.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_File.Name = "lbl_File";
            this.lbl_File.Size = new System.Drawing.Size(356, 60);
            this.lbl_File.TabIndex = 9;
            this.lbl_File.Text = "影像檔案";
            this.lbl_File.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lst_File
            // 
            this.lst_File.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lst_File.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lst_File.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lst_File.HorizontalScrollbar = true;
            this.lst_File.IntegralHeight = false;
            this.lst_File.ItemHeight = 32;
            this.lst_File.Location = new System.Drawing.Point(4, 795);
            this.lst_File.Margin = new System.Windows.Forms.Padding(4);
            this.lst_File.Name = "lst_File";
            this.lst_File.Size = new System.Drawing.Size(356, 395);
            this.lst_File.TabIndex = 10;
            this.lst_File.SelectedIndexChanged += new System.EventHandler(this.lst_File_SelectedIndexChanged);
            // 
            // layoutPreview
            // 
            this.layoutPreview.ColumnCount = 1;
            this.layoutPreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPreview.Controls.Add(this.lbl_Preview, 0, 0);
            this.layoutPreview.Controls.Add(this.Pic_Image, 0, 1);
            this.layoutPreview.Controls.Add(this.layoutInfo, 0, 2);
            this.layoutPreview.Controls.Add(this.layoutFileActions, 0, 3);
            this.layoutPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPreview.Location = new System.Drawing.Point(376, 4);
            this.layoutPreview.Margin = new System.Windows.Forms.Padding(4);
            this.layoutPreview.Name = "layoutPreview";
            this.layoutPreview.RowCount = 4;
            this.layoutPreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.layoutPreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.layoutPreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.layoutPreview.Size = new System.Drawing.Size(1682, 1194);
            this.layoutPreview.TabIndex = 11;
            // 
            // lbl_Preview
            // 
            this.lbl_Preview.AutoEllipsis = true;
            this.lbl_Preview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Preview.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Preview.Location = new System.Drawing.Point(4, 0);
            this.lbl_Preview.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Preview.Name = "lbl_Preview";
            this.lbl_Preview.Size = new System.Drawing.Size(1674, 60);
            this.lbl_Preview.TabIndex = 12;
            this.lbl_Preview.Text = "影像預覽";
            this.lbl_Preview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Pic_Image
            // 
            this.Pic_Image.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(34)))), ((int)(((byte)(37)))));
            this.Pic_Image.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Pic_Image.Location = new System.Drawing.Point(4, 64);
            this.Pic_Image.Margin = new System.Windows.Forms.Padding(4);
            this.Pic_Image.Name = "Pic_Image";
            this.Pic_Image.Size = new System.Drawing.Size(1674, 1054);
            this.Pic_Image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pic_Image.TabIndex = 13;
            this.Pic_Image.TabStop = false;
            // 
            // layoutInfo
            // 
            this.layoutInfo.ColumnCount = 2;
            this.layoutInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 71F));
            this.layoutInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29F));
            this.layoutInfo.Controls.Add(this.lbl_FileName, 0, 0);
            this.layoutInfo.Controls.Add(this.lbl_Resolution, 1, 0);
            this.layoutInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutInfo.Location = new System.Drawing.Point(4, 1126);
            this.layoutInfo.Margin = new System.Windows.Forms.Padding(4);
            this.layoutInfo.Name = "layoutInfo";
            this.layoutInfo.RowCount = 1;
            this.layoutInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutInfo.Size = new System.Drawing.Size(1674, 64);
            this.layoutInfo.TabIndex = 14;
            // 
            // lbl_FileName
            // 
            this.lbl_FileName.AutoEllipsis = true;
            this.lbl_FileName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_FileName.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.lbl_FileName.Location = new System.Drawing.Point(4, 0);
            this.lbl_FileName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_FileName.Name = "lbl_FileName";
            this.lbl_FileName.Size = new System.Drawing.Size(1180, 64);
            this.lbl_FileName.TabIndex = 15;
            this.lbl_FileName.Text = "尚無影像";
            this.lbl_FileName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Resolution
            // 
            this.lbl_Resolution.AutoEllipsis = true;
            this.lbl_Resolution.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Resolution.Font = new System.Drawing.Font("微軟正黑體", 11F);
            this.lbl_Resolution.Location = new System.Drawing.Point(1192, 0);
            this.lbl_Resolution.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Resolution.Name = "lbl_Resolution";
            this.lbl_Resolution.Size = new System.Drawing.Size(478, 64);
            this.lbl_Resolution.TabIndex = 16;
            this.lbl_Resolution.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // History
            // 
            this.layoutFileActions.Name = "layoutFileActions";
            this.layoutFileActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutFileActions.ColumnCount = 3;
            this.layoutFileActions.RowCount = 1;
            this.layoutFileActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.layoutFileActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31F));
            this.layoutFileActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31F));
            this.layoutFileActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutFileActions.Controls.Add(this.btn_QuickNote, 0, 0);
            this.layoutFileActions.Controls.Add(this.btn_Rename, 1, 0);
            this.layoutFileActions.Controls.Add(this.btn_Delete, 2, 0);
            this.btn_QuickNote.Name = "btn_QuickNote";
            this.btn_QuickNote.Text = "快速備註（加 A）";
            this.btn_QuickNote.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.btn_QuickNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_QuickNote.TabIndex = 0;
            this.btn_Rename.Name = "btn_Rename";
            this.btn_Rename.Text = "修改檔名";
            this.btn_Rename.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Rename.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Rename.TabIndex = 1;
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Text = "刪除影像";
            this.btn_Delete.ForeColor = System.Drawing.Color.Firebrick;
            this.btn_Delete.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Delete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Delete.TabIndex = 2;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            this.btn_Rename.Click += new System.EventHandler(this.btn_Rename_Click);
            this.btn_QuickNote.Click += new System.EventHandler(this.btn_QuickNote_Click);
            this.lst_Month.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.DrawEntry);
            this.lst_Month.FontChanged += new System.EventHandler(this.List_FontChanged);
            this.lst_Day.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.DrawEntry);
            this.lst_Day.FontChanged += new System.EventHandler(this.List_FontChanged);
            this.lst_Hour.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.DrawEntry);
            this.lst_Hour.FontChanged += new System.EventHandler(this.List_FontChanged);
            this.lst_File.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.DrawEntry);
            this.lst_File.FontChanged += new System.EventHandler(this.List_FontChanged);
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(2086, 1226);
            this.Controls.Add(this.layoutHistory);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1279, 797);
            this.Name = "History";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "PMC_U 管內檢測 － 歷史查詢";
            this.layoutHistory.ResumeLayout(false);
            this.layoutFolders.ResumeLayout(false);
            this.layoutPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Image)).EndInit();
            this.layoutInfo.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutHistory;
        private System.Windows.Forms.TableLayoutPanel layoutFolders;
        private System.Windows.Forms.Label lbl_Month;
        private System.Windows.Forms.ListBox lst_Month;
        private System.Windows.Forms.Label lbl_Day;
        private System.Windows.Forms.ListBox lst_Day;
        private System.Windows.Forms.Label lbl_Hour;
        private System.Windows.Forms.ListBox lst_Hour;
        private System.Windows.Forms.Label lbl_File;
        private System.Windows.Forms.ListBox lst_File;
        private System.Windows.Forms.TableLayoutPanel layoutPreview;
        private System.Windows.Forms.Label lbl_Preview;
        private System.Windows.Forms.PictureBox Pic_Image;
        private System.Windows.Forms.TableLayoutPanel layoutInfo;
        private System.Windows.Forms.Label lbl_FileName;
        private System.Windows.Forms.Label lbl_Resolution;
        private System.Windows.Forms.TableLayoutPanel layoutFileActions;
        private System.Windows.Forms.Button btn_QuickNote;
        private System.Windows.Forms.Button btn_Rename;
        private System.Windows.Forms.Button btn_Delete;
    }
}
