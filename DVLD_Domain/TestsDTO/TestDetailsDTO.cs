using System;

namespace DVLD_Domain.TestsDTO
{
    // A test before it is taken: used to schedule it and to take it.
    public class TestDetailsDTO
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int TestTypeID { get; set; }
        public string TestTypeTitle { get; set; }
        public string ClassName { get; set; }
        public string FullName { get; set; }
        public int Trial { get; set; }
        public decimal TestFees { get; set; }
        public decimal RetakeFees { get; set; }
        public DateTime AppointmentDate { get; set; }
    }
}
