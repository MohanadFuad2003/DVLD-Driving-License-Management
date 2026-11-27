using DVLD_Domain.LicensesDTO;

namespace DVLD_Domain.InternationalLicensesDTO
{
    public class InternationalLicenseDetailsDTO : LicenseCardDTO
    {
        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
    }
}
