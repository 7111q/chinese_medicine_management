using System;
using System.Windows.Forms;
using ChineseMedicineManagement.WinForms.Models;
using ChineseMedicineManagement.WinForms.Repositories;

namespace ChineseMedicineManagement.WinForms
{
    public partial class AddRecordForm : Form
    {
        private readonly InMemoryInventoryRepository _repo;
        private readonly bool _isIn;

        public AddRecordForm(InMemoryInventoryRepository repo, bool isIn)
        {
            _repo = repo;
            _isIn = isIn;
            InitializeComponent();
            this.Text = isIn ? "新增入库单" : "新增出库单";
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var record = new InventoryRecord
            {
                MedicineCode = txtCode.Text.Trim(),
                Quantity = int.Parse(txtQty.Text),
                Type = _isIn ? RecordType.In : RecordType.Out,
                RecordTime = dtpTime.Value,
                CreatedBy = txtCreatedBy.Text,
                Remark = txtRemark.Text
            };
            _repo.Add(record);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
