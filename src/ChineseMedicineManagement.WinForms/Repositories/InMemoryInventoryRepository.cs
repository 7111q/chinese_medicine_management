using System.Collections.Generic;
using System.Linq;
using ChineseMedicineManagement.WinForms.Models;

namespace ChineseMedicineManagement.WinForms.Repositories
{
    public class InMemoryInventoryRepository
    {
        private readonly List<InventoryRecord> _records = new List<InventoryRecord>();

        public IEnumerable<InventoryRecord> GetAll() => _records.OrderByDescending(r => r.RecordTime);

        public void Add(InventoryRecord record) => _records.Add(record);

        public IEnumerable<InventoryRecord> GetByMedicine(string code) => _records.Where(r => r.MedicineCode == code);
    }
}
