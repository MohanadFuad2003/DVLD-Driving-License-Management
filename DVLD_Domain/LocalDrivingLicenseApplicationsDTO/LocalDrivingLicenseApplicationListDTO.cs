using System;

namespace DVLD_Domain.LocalDrivingLicenseApplicationsDTO
{
    public class LocalDrivingLicenseApplicationListDTO
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public string ClassName { get; set; }
        public string NationalNo { get; set; }
        public string FullName { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int PassedTestCount { get; set; }
        public string Status { get; set; }
    }
}
