using System;

namespace DVLD_Domain.LocalDrivingLicenseApplicationsDTO
{
    public class LocalDrivingLicenseApplicationDetailsDTO
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public DateTime ApplicationDate { get; set; }
        public decimal PaidFees { get; set; }
        public string CreatedByUserName { get; set; }
        public int PassedTestCount { get; set; }
        public int RequiredTestCount { get; set; }
        public int? LicenseID { get; set; }
    }
}