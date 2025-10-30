namespace UDiskManage
{
    partial class ScanForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.lbScanUDiskID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbScanResult = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbScanDetail = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "U Disk ID：";
            // 
            // lbScanUDiskID
            // 
            this.lbScanUDiskID.AutoSize = true;
            this.lbScanUDiskID.Location = new System.Drawing.Point(105, 27);
            this.lbScanUDiskID.Name = "lbScanUDiskID";
            this.lbScanUDiskID.Size = new System.Drawing.Size(53, 12);
            this.lbScanUDiskID.TabIndex = 6;
            this.lbScanUDiskID.Text = "xxxxxxxx";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 12);
            this.label2.TabIndex = 7;
            this.label2.Text = "Scan Result：";
            // 
            // cbScanResult
            // 
            this.cbScanResult.FormattingEnabled = true;
            this.cbScanResult.Items.AddRange(new object[] {
            "Y",
            "N"});
            this.cbScanResult.Location = new System.Drawing.Point(107, 71);
            this.cbScanResult.Name = "cbScanResult";
            this.cbScanResult.Size = new System.Drawing.Size(61, 20);
            this.cbScanResult.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 12);
            this.label3.TabIndex = 9;
            this.label3.Text = "Scan Detail：";
            // 
            // tbScanDetail
            // 
            this.tbScanDetail.Location = new System.Drawing.Point(107, 135);
            this.tbScanDetail.Multiline = true;
            this.tbScanDetail.Name = "tbScanDetail";
            this.tbScanDetail.Size = new System.Drawing.Size(298, 141);
            this.tbScanDetail.TabIndex = 10;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(107, 326);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(75, 23);
            this.btnSubmit.TabIndex = 11;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(306, 326);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // ScanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(438, 423);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.tbScanDetail);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbScanResult);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbScanUDiskID);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ScanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ScanForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbScanUDiskID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbScanResult;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbScanDetail;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnCancel;
    }
}