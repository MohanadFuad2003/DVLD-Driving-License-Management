using System;

namespace DVLD_Domain.LicensesDTO
{
    // The information shared by the local and the international license.
    public class LicenseCardDTO
    {
        public int DriverID { get; set; }
        public string NationalNo { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gendor { get; set; }
        public string ImagePath { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
