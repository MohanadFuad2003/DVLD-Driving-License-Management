using System;

namespace DVLD_Domain.DetainedLicensesDTO
{
    public class DetainedLicenseListDTO
    {
        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public string NationalNo { get; set; }
        public string FullName { get; set; }
        public DateTime DetainDate { get; set; }
        public string DetainReason { get; set; }
        public decimal FineFees { get; set; }
        public bool IsReleased { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? ReleaseApplicationID { get; set; }
        public int PersonID { get; set; }
    }
}
