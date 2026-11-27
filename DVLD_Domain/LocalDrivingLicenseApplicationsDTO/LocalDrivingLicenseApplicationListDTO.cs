using System;

namespace DVLD_Domain.LocalDrivingLicenseApplicationsDTO
{
    public class LocalDrivingLicenseApplicationListDTO
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public string ServiceName { get; set; }
        public string ClassName { get; set; }
        public string NationalNo { get; set; }
        public string FullName { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int PassedTestCount { get; set; }
        public string Status { get; set; }
        public int ApplicationID { get; set; }
        public int ApplicationTypeID { get; set; }
        public int ApplicantPersonID { get; set; }
        public int RequiredTestCount { get; set; }
        public int? LicenseID { get; set; }
    }
}
