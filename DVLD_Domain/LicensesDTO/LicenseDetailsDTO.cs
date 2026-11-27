namespace DVLD_Domain.LicensesDTO
{
    public class LicenseDetailsDTO : LicenseCardDTO
    {
        public int LicenseID { get; set; }
        public int PersonID { get; set; }
        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string Notes { get; set; }
        public string IssueReason { get; set; }
        public bool IsDetained { get; set; }
    }
}
