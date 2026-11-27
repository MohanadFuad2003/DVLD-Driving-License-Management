using System;

namespace DVLD_Domain.TestsDTO
{
    public class AddTestAppointmentDTO : TestAppointmentKeyDTO
    {
        public DateTime AppointmentDate { get; set; }
        public int CreatedByUserID { get; set; }
    }
}
