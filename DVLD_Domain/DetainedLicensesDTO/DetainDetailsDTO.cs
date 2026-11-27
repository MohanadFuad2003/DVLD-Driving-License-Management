using System;

namespace DVLD_Domain.DetainedLicensesDTO
{
    public class DetainDetailsDTO
    {
        public int DetainID { get; set; }
        public DateTime DetainDate { get; set; }
        public string DetainReason { get; set; }
        public decimal FineFees { get; set; }
    }
}
