namespace ChineseMedicineManagement.WinForms
{
    partial class InventoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.Button btnAddIn;
        private System.Windows.Forms.Button btnAddOut;

        private void InitializeComponent()
        {
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.btnAddIn = new System.Windows.Forms.Button();
            this.btnAddOut = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // dgvRecords
            // 
            this.dgvRecords.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecords.Location = new System.Drawing.Point(12, 12);
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.Size = new System.Drawing.Size(760, 380);
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // btnAddIn
            // 
            this.btnAddIn.Location = new System.Drawing.Point(12, 400);
            this.btnAddIn.Name = "btnAddIn";
            this.btnAddIn.Size = new System.Drawing.Size(100, 30);
            this.btnAddIn.Text = "新增入库";
            this.btnAddIn.Click += new System.EventHandler(this.btnAddIn_Click);
            // 
            // btnAddOut
            // 
            this.btnAddOut.Location = new System.Drawing.Point(120, 400);
            this.btnAddOut.Name = "btnAddOut";
            this.btnAddOut.Size = new System.Drawing.Size(100, 30);
            this.btnAddOut.Text = "新增出库";
            this.btnAddOut.Click += new System.EventHandler(this.btnAddOut_Click);
            // 
            // InventoryForm
            // 
            this.ClientSize = new System.Drawing.Size(784, 441);
            this.Controls.Add(this.dgvRecords);
            this.Controls.Add(this.btnAddIn);
            this.Controls.Add(this.btnAddOut);
            this.Name = "InventoryForm";
            this.Text = "库存台账";
            this.ResumeLayout(false);
        }
    }
}
