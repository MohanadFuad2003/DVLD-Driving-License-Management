using System;

namespace DVLD_Domain.ApplicationsDTO
{
    public class ApplicationListDTO
    {
        public int ApplicationID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public string NationalNo { get; set; }
        public string FullName { get; set; }
        public DateTime ApplicationDate { get; set; }
        public decimal PaidFees { get; set; }
        public string Status { get; set; }
        public string CreatedByUserName { get; set; }
        public int ApplicationTypeID { get; set; }
        public int? LocalDrivingLicenseApplicationID { get; set; }
    }
}
