using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.Responses;
using DVLD_Domain.TestsDTO;
using System.Collections.Generic;

namespace DVLD_Business.BusinessTests
{
    public static class clsTests
    {
        public static GenericResponse<List<TestAppointmentListDTO>> GetAppointments(TestAppointmentKeyDTO key)
        {
            return DataHelper.ExecuteList<TestAppointmentListDTO>("sp_GetTestAppointments", key);
        }

        // The fees and the trial of a test that is not scheduled yet.
        public static GenericResponse<TestDetailsDTO> GetNewAppointment(TestAppointmentKeyDTO key)
        {
            var response = DataHelper.ExecuteList<TestDetailsDTO>("sp_GetNewTestAppointment", key);

            if (!response.IsSuccess)
                return GenericResponse<TestDetailsDTO>.Fail(response.OutputMessage);

            if (response.Data.Count == 0)
                return GenericResponse<TestDetailsDTO>.Fail("Record not found.");

            return GenericResponse<TestDetailsDTO>.Success(response.Data[0]);
        }

        public static GenericResponse<TestDetailsDTO> GetAppointmentByID(int testAppointmentID)
        {
            return DataHelper.ExecuteSingleRow<TestDetailsDTO>("sp_GetTestAppointmentByID", testAppointmentID);
        }

        public static GenericResponse<int> AddAppointment(AddTestAppointmentDTO appointment)
        {
            return DataHelper.ExecuteScalar<int>("sp_AddTestAppointment", appointment);
        }

        public static GenericResponse<int> UpdateAppointment(UpdateTestAppointmentDTO appointment)
        {
            return DataHelper.ExecuteNonQuery("sp_UpdateTestAppointment", appointment);
        }

        public static GenericResponse<int> AddTest(AddTestDTO test)
        {
            return DataHelper.ExecuteScalar<int>("sp_AddTest", test);
        }
    }
}
