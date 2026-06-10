namespace ChineseMedicineManagement.WinForms
{
    partial class AddRecordForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.TextBox txtCreatedBy;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.Button btnOk;

        private void InitializeComponent()
        {
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.txtCreatedBy = new System.Windows.Forms.TextBox();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.btnOk = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(24, 24);
            this.txtCode.Name = "txtCode";
            this.txtCode.PlaceholderText = "药品编码";
            this.txtCode.Size = new System.Drawing.Size(260, 23);
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(24, 64);
            this.txtQty.Name = "txtQty";
            this.txtQty.PlaceholderText = "数量";
            this.txtQty.Size = new System.Drawing.Size(260, 23);
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Location = new System.Drawing.Point(24, 104);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.PlaceholderText = "操作人";
            this.txtCreatedBy.Size = new System.Drawing.Size(260, 23);
            // 
            // dtpTime
            // 
            this.dtpTime.Location = new System.Drawing.Point(24, 144);
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.Size = new System.Drawing.Size(260, 23);
            // 
            // txtRemark
            // 
            this.txtRemark.Location = new System.Drawing.Point(24, 184);
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.PlaceholderText = "备注";
            this.txtRemark.Size = new System.Drawing.Size(260, 23);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(209, 224);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 28);
            this.btnOk.Text = "确定";
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // AddRecordForm
            // 
            this.ClientSize = new System.Drawing.Size(308, 270);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.txtCreatedBy);
            this.Controls.Add(this.dtpTime);
            this.Controls.Add(this.txtRemark);
            this.Controls.Add(this.btnOk);
            this.Name = "AddRecordForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
