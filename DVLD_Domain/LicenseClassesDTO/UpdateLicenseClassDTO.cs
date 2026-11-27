namespace DVLD_Domain.LicenseClassesDTO
{
    public class UpdateLicenseClassDTO
    {
        public int LicenseClassID { get; set; }
        public byte MinimumAllowedAge { get; set; }
        public byte DefaultValidityLength { get; set; }
        public decimal ClassFees { get; set; }
    }
}