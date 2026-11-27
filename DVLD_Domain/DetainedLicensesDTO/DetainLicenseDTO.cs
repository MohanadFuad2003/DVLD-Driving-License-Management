using DVLD_Domain.LicensesDTO;

namespace DVLD_Domain.DetainedLicensesDTO
{
    public class DetainLicenseDTO : LicenseServiceDTO
    {
        public decimal FineFees { get; set; }
        public string DetainReason { get; set; }
    }
}
