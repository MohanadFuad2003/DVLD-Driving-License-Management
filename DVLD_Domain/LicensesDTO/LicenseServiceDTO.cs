namespace DVLD_Domain.LicensesDTO
{
    // A service on an existing license (renew, release, international...).
    public class LicenseServiceDTO
    {
        public int LicenseID { get; set; }
        public int CreatedByUserID { get; set; }
    }
}
