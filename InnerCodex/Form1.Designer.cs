namespace InnerCodex
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.Pic_Image = new System.Windows.Forms.PictureBox();
            this.btn_GrabStart = new System.Windows.Forms.Button();
            this.btn_GrabEnd = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lst_Device = new System.Windows.Forms.ListBox();
            this.btn_LightTurn = new System.Windows.Forms.Button();
            this.btn_UsbMonitor = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Image)).BeginInit();
            this.SuspendLayout();
            // 
            // Pic_Image
            // 
            this.Pic_Image.Location = new System.Drawing.Point(33, 35);
            this.Pic_Image.Name = "Pic_Image";
            this.Pic_Image.Size = new System.Drawing.Size(637, 452);
            this.Pic_Image.TabIndex = 0;
            this.Pic_Image.TabStop = false;
            // 
            // btn_GrabStart
            // 
            this.btn_GrabStart.Font = new System.Drawing.Font("微軟正黑體", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_GrabStart.Location = new System.Drawing.Point(52, 504);
            this.btn_GrabStart.Name = "btn_GrabStart";
            this.btn_GrabStart.Size = new System.Drawing.Size(185, 88);
            this.btn_GrabStart.TabIndex = 1;
            this.btn_GrabStart.Text = "影像擷取";
            this.btn_GrabStart.UseVisualStyleBackColor = true;
            // 
            // btn_GrabEnd
            // 
            this.btn_GrabEnd.Font = new System.Drawing.Font("微軟正黑體", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_GrabEnd.Location = new System.Drawing.Point(261, 504);
            this.btn_GrabEnd.Name = "btn_GrabEnd";
            this.btn_GrabEnd.Size = new System.Drawing.Size(185, 88);
            this.btn_GrabEnd.TabIndex = 2;
            this.btn_GrabEnd.Text = "結束";
            this.btn_GrabEnd.UseVisualStyleBackColor = true;
            // 
            // btn_Save
            // 
            this.btn_Save.Enabled = false;
            this.btn_Save.Font = this.btn_GrabEnd.Font;
            this.btn_Save.Location = new System.Drawing.Point(470, 504);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(185, 88);
            this.btn_Save.TabIndex = 3;
            this.btn_Save.Text = "儲存影像";
            this.btn_Save.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(46, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 42);
            this.label1.TabIndex = 3;
            this.label1.Text = "擷取影像";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("微軟正黑體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(688, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 53);
            this.label2.TabIndex = 5;
            this.label2.Text = "顯示裝置";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lst_Device
            // 
            this.lst_Device.FormattingEnabled = true;
            this.lst_Device.ItemHeight = 18;
            this.lst_Device.Location = new System.Drawing.Point(694, 65);
            this.lst_Device.Name = "lst_Device";
            this.lst_Device.Size = new System.Drawing.Size(328, 148);
            this.lst_Device.TabIndex = 6;
            // 
            // btn_LightTurn
            // 
            this.btn_LightTurn.Font = new System.Drawing.Font("微軟正黑體", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_LightTurn.Location = new System.Drawing.Point(52, 608);
            this.btn_LightTurn.Name = "btn_LightTurn";
            this.btn_LightTurn.Size = new System.Drawing.Size(185, 88);
            this.btn_LightTurn.TabIndex = 7;
            this.btn_LightTurn.Text = "光源開啟";
            this.btn_LightTurn.UseVisualStyleBackColor = true;
            this.btn_LightTurn.Click += new System.EventHandler(this.btn_LightTurn_Click);
            // 
            // btn_UsbMonitor
            // 
            this.btn_UsbMonitor.Font = this.btn_LightTurn.Font;
            this.btn_UsbMonitor.Location = new System.Drawing.Point(261, 608);
            this.btn_UsbMonitor.Name = "btn_UsbMonitor";
            this.btn_UsbMonitor.Size = new System.Drawing.Size(185, 88);
            this.btn_UsbMonitor.TabIndex = 8;
            this.btn_UsbMonitor.Text = "USB 監測";
            this.btn_UsbMonitor.UseVisualStyleBackColor = true;
            this.btn_UsbMonitor.Click += new System.EventHandler(this.btn_UsbMonitor_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1319, 815);
            this.Controls.Add(this.btn_UsbMonitor);
            this.Controls.Add(this.btn_LightTurn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.btn_GrabEnd);
            this.Controls.Add(this.btn_GrabStart);
            this.Controls.Add(this.Pic_Image);
            this.Controls.Add(this.lst_Device);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Image)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox Pic_Image;
        private System.Windows.Forms.Button btn_GrabStart;
        private System.Windows.Forms.Button btn_GrabEnd;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lst_Device;
        private System.Windows.Forms.Button btn_LightTurn;
        private System.Windows.Forms.Button btn_UsbMonitor;
    }
}

