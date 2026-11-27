using System;

namespace DVLD_Domain.LicensesDTO
{
    public class LicenseListDTO
    {
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public string ClassName { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string IssueReason { get; set; }
        public bool IsActive { get; set; }
    }
}
