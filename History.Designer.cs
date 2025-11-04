namespace UDiskManage
{
    partial class History
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dtgvInOut = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dtgvScanHistory = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgvInOut)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgvScanHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(2133, 1073);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dtgvInOut);
            this.tabPage1.Location = new System.Drawing.Point(10, 48);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage1.Size = new System.Drawing.Size(2113, 1015);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Inbound/Outbound Historial";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dtgvInOut
            // 
            this.dtgvInOut.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgvInOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgvInOut.Location = new System.Drawing.Point(8, 7);
            this.dtgvInOut.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.dtgvInOut.Name = "dtgvInOut";
            this.dtgvInOut.RowHeadersVisible = false;
            this.dtgvInOut.RowHeadersWidth = 102;
            this.dtgvInOut.Size = new System.Drawing.Size(2097, 1001);
            this.dtgvInOut.TabIndex = 0;
            this.dtgvInOut.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgvInOut_CellContentClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dtgvScanHistory);
            this.tabPage2.Location = new System.Drawing.Point(10, 48);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.tabPage2.Size = new System.Drawing.Size(2113, 1015);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Scan History";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dtgvScanHistory
            // 
            this.dtgvScanHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgvScanHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgvScanHistory.Location = new System.Drawing.Point(8, 7);
            this.dtgvScanHistory.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.dtgvScanHistory.Name = "dtgvScanHistory";
            this.dtgvScanHistory.RowHeadersVisible = false;
            this.dtgvScanHistory.RowHeadersWidth = 102;
            this.dtgvScanHistory.Size = new System.Drawing.Size(2097, 1001);
            this.dtgvScanHistory.TabIndex = 0;
            // 
            // History
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2133, 1073);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.Name = "History";
            this.Text = "History";
            this.Load += new System.EventHandler(this.History_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgvInOut)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgvScanHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dtgvInOut;
        private System.Windows.Forms.DataGridView dtgvScanHistory;
    }
}