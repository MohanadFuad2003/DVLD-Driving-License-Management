using System;

namespace DVLD_Domain.TestsDTO
{
    public class TestAppointmentListDTO
    {
        public int TestAppointmentID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int? RetakeTestApplicationID { get; set; }
        public string Result { get; set; }
        public byte? Grade { get; set; }
        public string Notes { get; set; }
        public bool IsLocked { get; set; }
    }
}
