namespace DVLD_Domain.TestsDTO
{
    public class AddTestDTO
    {
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public byte? Grade { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }
    }
}
