using System;

namespace DVLD_Domain.ApplicationsDTO
{
    public class ApplicationDetailsDTO
    {
        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public string FullName { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public DateTime ApplicationDate { get; set; }
        public DateTime LastStatusDate { get; set; }
        public string Status { get; set; }
        public decimal PaidFees { get; set; }
        public string CreatedByUserName { get; set; }
    }
}
