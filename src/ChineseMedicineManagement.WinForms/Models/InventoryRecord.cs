using System;

namespace ChineseMedicineManagement.WinForms.Models
{
    public enum RecordType { In, Out }

    public class InventoryRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string MedicineCode { get; set; }
        public RecordType Type { get; set; }
        public int Quantity { get; set; }
        public DateTime RecordTime { get; set; }
        public string CreatedBy { get; set; }
        public string Remark { get; set; }
    }
}
