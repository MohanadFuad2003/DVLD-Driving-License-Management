namespace DVLD_Domain.ApplicationTypesDTO
{
    public class ApplicationTypeDTO
    {
        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees { get; set; }
        public byte? ValidityLength { get; set; }
    }
}
