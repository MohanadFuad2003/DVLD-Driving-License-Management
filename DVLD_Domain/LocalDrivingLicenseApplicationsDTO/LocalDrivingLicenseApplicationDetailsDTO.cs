using System;

namespace DVLD_Domain.LocalDrivingLicenseApplicationsDTO
{
    public class LocalDrivingLicenseApplicationDetailsDTO
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public int LicenseClassID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public decimal PaidFees { get; set; }
        public byte ApplicationStatus { get; set; }
        public string CreatedByUserName { get; set; }
    }
}
