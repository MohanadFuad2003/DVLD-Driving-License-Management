using System;

namespace DVLD_Domain.InternationalLicensesDTO
{
    public class InternationalLicenseListDTO
    {
        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public string NationalNo { get; set; }
        public string FullName { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int PersonID { get; set; }
    }
}
