using System;
using System.Linq;
using System.Windows.Forms;
using ChineseMedicineManagement.WinForms.Repositories;

namespace ChineseMedicineManagement.WinForms
{
    public partial class InventoryForm : Form
    {
        private readonly InMemoryInventoryRepository _repo;

        public InventoryForm(InMemoryInventoryRepository repo)
        {
            _repo = repo;
            InitializeComponent();
            LoadRecords();
        }

        private void LoadRecords()
        {
            dgvRecords.DataSource = _repo.GetAll().ToList();
        }

        private void btnAddIn_Click(object sender, EventArgs e)
        {
            using (var f = new AddRecordForm(_repo, true))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadRecords();
                }
            }
        }

        private void btnAddOut_Click(object sender, EventArgs e)
        {
            using (var f = new AddRecordForm(_repo, false))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadRecords();
                }
            }
        }
    }
}
