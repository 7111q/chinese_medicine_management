namespace ChineseMedicineManagement.WinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripMenuItem systemMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pharmacistMenuItem;
        private System.Windows.Forms.ToolStripMenuItem medicineMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inventoryMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpMenuItem;

        private System.Windows.Forms.ToolStripMenuItem sysManagePharmacistsItem;
        private System.Windows.Forms.ToolStripMenuItem medAddItem;
        private System.Windows.Forms.ToolStripMenuItem medEditItem;
        private System.Windows.Forms.ToolStripMenuItem medQueryItem;
        private System.Windows.Forms.ToolStripMenuItem invInItem;
        private System.Windows.Forms.ToolStripMenuItem invOutItem;
        private System.Windows.Forms.ToolStripMenuItem invQueryItem;
        private System.Windows.Forms.ToolStripMenuItem rptAllOutItem;
        private System.Windows.Forms.ToolStripMenuItem rptInventoryItem;
        private System.Windows.Forms.ToolStripMenuItem rptNearExpiryItem;
        private System.Windows.Forms.ToolStripMenuItem rptWorkloadItem;
        private System.Windows.Forms.ToolStripMenuItem helpAboutItem;

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.systemMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pharmacistMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.medicineMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventoryMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            this.sysManagePharmacistsItem = new System.Windows.Forms.ToolStripMenuItem();
            this.medAddItem = new System.Windows.Forms.ToolStripMenuItem();
            this.medEditItem = new System.Windows.Forms.ToolStripMenuItem();
            this.medQueryItem = new System.Windows.Forms.ToolStripMenuItem();
            this.invInItem = new System.Windows.Forms.ToolStripMenuItem();
            this.invOutItem = new System.Windows.Forms.ToolStripMenuItem();
            this.invQueryItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rptAllOutItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rptInventoryItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rptNearExpiryItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rptWorkloadItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpAboutItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.systemMenuItem,
            this.pharmacistMenuItem,
            this.medicineMenuItem,
            this.inventoryMenuItem,
            this.reportsMenuItem,
            this.helpMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";

            // systemMenuItem
            this.systemMenuItem.Name = "systemMenuItem";
            this.systemMenuItem.Text = "系统";
            this.systemMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.sysManagePharmacistsItem });

            this.sysManagePharmacistsItem.Name = "sysManagePharmacistsItem";
            this.sysManagePharmacistsItem.Text = "药师权限管理";
            this.sysManagePharmacistsItem.Click += new System.EventHandler(this.sysManagePharmacistsItem_Click);

            // pharmacistMenuItem (alias for clarity)
            this.pharmacistMenuItem.Name = "pharmacistMenuItem";
            this.pharmacistMenuItem.Text = "药师管理";

            // medicineMenuItem
            this.medicineMenuItem.Name = "medicineMenuItem";
            this.medicineMenuItem.Text = "中成药信息";
            this.medicineMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.medAddItem, this.medEditItem, this.medQueryItem });

            this.medAddItem.Name = "medAddItem";
            this.medAddItem.Text = "新增药品档案";
            this.medAddItem.Click += new System.EventHandler(this.medAddItem_Click);

            this.medEditItem.Name = "medEditItem";
            this.medEditItem.Text = "修改药品信息";
            this.medEditItem.Click += new System.EventHandler(this.medEditItem_Click);

            this.medQueryItem.Name = "medQueryItem";
            this.medQueryItem.Text = "查询药品信息";
            this.medQueryItem.Click += new System.EventHandler(this.medQueryItem_Click);

            // inventoryMenuItem
            this.inventoryMenuItem.Name = "inventoryMenuItem";
            this.inventoryMenuItem.Text = "库存管理";
            this.inventoryMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.invInItem, this.invOutItem, this.invQueryItem });

            this.invInItem.Name = "invInItem";
            this.invInItem.Text = "入库开单";
            this.invInItem.Click += new System.EventHandler(this.invInItem_Click);

            this.invOutItem.Name = "invOutItem";
            this.invOutItem.Text = "出库开单";
            this.invOutItem.Click += new System.EventHandler(this.invOutItem_Click);

            this.invQueryItem.Name = "invQueryItem";
            this.invQueryItem.Text = "库存查询";
            this.invQueryItem.Click += new System.EventHandler(this.invQueryItem_Click);

            // reportsMenuItem
            this.reportsMenuItem.Name = "reportsMenuItem";
            this.reportsMenuItem.Text = "数据统计";
            this.reportsMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.rptAllOutItem, this.rptInventoryItem, this.rptNearExpiryItem, this.rptWorkloadItem });

            this.rptAllOutItem.Name = "rptAllOutItem";
            this.rptAllOutItem.Text = "全部出库单据查询";
            this.rptAllOutItem.Click += new System.EventHandler(this.rptAllOutItem_Click);

            this.rptInventoryItem.Name = "rptInventoryItem";
            this.rptInventoryItem.Text = "现有库存查询";
            this.rptInventoryItem.Click += new System.EventHandler(this.rptInventoryItem_Click);

            this.rptNearExpiryItem.Name = "rptNearExpiryItem";
            this.rptNearExpiryItem.Text = "近效期药品统计";
            this.rptNearExpiryItem.Click += new System.EventHandler(this.rptNearExpiryItem_Click);

            this.rptWorkloadItem.Name = "rptWorkloadItem";
            this.rptWorkloadItem.Text = "药师工作量统计";
            this.rptWorkloadItem.Click += new System.EventHandler(this.rptWorkloadItem_Click);

            // helpMenuItem
            this.helpMenuItem.Name = "helpMenuItem";
            this.helpMenuItem.Text = "帮助";
            this.helpMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.helpAboutItem });

            this.helpAboutItem.Name = "helpAboutItem";
            this.helpAboutItem.Text = "关于";
            this.helpAboutItem.Click += new System.EventHandler(this.helpAboutItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "中成药管理系统 - 主界面";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
