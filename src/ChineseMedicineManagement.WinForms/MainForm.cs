using System.Windows.Forms;
using ChineseMedicineManagement.WinForms.Auth;
using ChineseMedicineManagement.WinForms.Repositories;

namespace ChineseMedicineManagement.WinForms
{
    public partial class MainForm : Form
    {
        private readonly Role _role;
        private readonly string _displayName;
        private readonly InMemoryInventoryRepository _inventoryRepo = new InMemoryInventoryRepository();

        public MainForm(Role role, string displayName)
        {
            _role = role;
            _displayName = displayName;
            InitializeComponent();
            ApplyRolePermissions();
        }

        private void ApplyRolePermissions()
        {
            // adapt UI based on role
            this.Text = $"中成药管理系统 - 主界面 ({_displayName} - {_role})";

            // default disable all then enable based on role
            sysManagePharmacistsItem.Enabled = false;
            medAddItem.Enabled = false;
            medEditItem.Enabled = false;
            medQueryItem.Enabled = false;
            invInItem.Enabled = false;
            invOutItem.Enabled = false;
            invQueryItem.Enabled = false;
            rptAllOutItem.Enabled = false;
            rptInventoryItem.Enabled = false;
            rptNearExpiryItem.Enabled = false;
            rptWorkloadItem.Enabled = false;

            switch (_role)
            {
                case Role.SystemAdmin:
                    // system admin: manage pharmacists, view reports, but cannot do in/out operations
                    sysManagePharmacistsItem.Enabled = true;
                    medQueryItem.Enabled = true;
                    rptAllOutItem.Enabled = true;
                    rptInventoryItem.Enabled = true;
                    rptNearExpiryItem.Enabled = true;
                    rptWorkloadItem.Enabled = true;
                    break;
                case Role.PharmacyAdmin:
                    // pharmacy admin: full capabilities except system-level user management
                    medAddItem.Enabled = true;
                    medEditItem.Enabled = true;
                    medQueryItem.Enabled = true;
                    invInItem.Enabled = true;
                    invOutItem.Enabled = true;
                    invQueryItem.Enabled = true;
                    rptAllOutItem.Enabled = true;
                    rptInventoryItem.Enabled = true;
                    rptNearExpiryItem.Enabled = true;
                    rptWorkloadItem.Enabled = true;
                    break;
                case Role.Operator:
                    // operator: only out operations and queries
                    medQueryItem.Enabled = true;
                    invOutItem.Enabled = true;
                    invQueryItem.Enabled = true;
                    rptInventoryItem.Enabled = true;
                    rptNearExpiryItem.Enabled = true;
                    break;
            }
        }

        // menu event handlers (stub implementations)
        private void sysManagePharmacistsItem_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("药师权限管理（系统管理员） - 后续实现界面", "药师权限管理");
        }

        private void medAddItem_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("新增药品档案 - 后续实现", "新增药品");
        }

        private void medEditItem_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("修改药品信息 - 后续实现", "修改药品");
        }

        private void medQueryItem_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("查询药品信息 - 后续实现", "查询药品");
        }

        private void invInItem_Click(object sender, System.EventArgs e)
        {
            // open inventory form with repo and focus on adding in record
            var f = new InventoryForm(_inventoryRepo);
            f.ShowDialog();
        }

        private void invOutItem_Click(object sender, System.EventArgs e)
        {
            var f = new InventoryForm(_inventoryRepo);
            f.ShowDialog();
        }

        private void invQueryItem_Click(object sender, System.EventArgs e)
        {
            var f = new InventoryForm(_inventoryRepo);
            f.ShowDialog();
        }

        private void rptAllOutItem_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("全部出库单据查询 - 后续实现", "报表");
        }

        private void rptInventoryItem_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("现有库存查询 - 后续实现", "报表");
        }

        private void rptNearExpiryItem_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("近效期药品统计 - 后续实现", "报表");
        }

        private void rptWorkloadItem_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("药师工作量统计 - 后续实现", "报表");
        }

        private void helpAboutItem_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("中成药管理系统 课程设计\n版本：初始骨架", "关于");
        }
    }
}
