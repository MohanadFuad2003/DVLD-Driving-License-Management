using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.Responses;
using DVLD_Domain.TestsDTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessTests
{
    public static class clsTests
    {
        public static async Task<GenericResponse<List<TestAppointmentListDTO>>> GetAppointmentsAsync(TestAppointmentKeyDTO key)
        {
            return await DataHelper.ExecuteListAsync<TestAppointmentListDTO>("sp_GetTestAppointments", key);
        }

        // The fees and the trial of a test that is not scheduled yet.
        public static async Task<GenericResponse<TestDetailsDTO>> GetNewAppointmentAsync(TestAppointmentKeyDTO key)
        {
            var response = await DataHelper.ExecuteListAsync<TestDetailsDTO>("sp_GetNewTestAppointment", key);

            if (!response.IsSuccess)
                return GenericResponse<TestDetailsDTO>.Fail(response.OutputMessage);

            if (response.Data.Count == 0)
                return GenericResponse<TestDetailsDTO>.Fail("Record not found.");

            return GenericResponse<TestDetailsDTO>.Success(response.Data[0]);
        }

        public static async Task<GenericResponse<TestDetailsDTO>> GetAppointmentByIDAsync(int testAppointmentID)
        {
            return await DataHelper.ExecuteSingleRowAsync<TestDetailsDTO>("sp_GetTestAppointmentByID", testAppointmentID);
        }

        public static async Task<GenericResponse<int>> AddAppointmentAsync(AddTestAppointmentDTO appointment)
        {
            return await DataHelper.ExecuteScalarAsync<int>("sp_AddTestAppointment", appointment);
        }

        public static async Task<GenericResponse<int>> UpdateAppointmentAsync(UpdateTestAppointmentDTO appointment)
        {
            return await DataHelper.ExecuteNonQueryAsync("sp_UpdateTestAppointment", appointment);
        }

        public static async Task<GenericResponse<int>> AddTestAsync(AddTestDTO test)
        {
            return await DataHelper.ExecuteScalarAsync<int>("sp_AddTest", test);
        }
    }
}
