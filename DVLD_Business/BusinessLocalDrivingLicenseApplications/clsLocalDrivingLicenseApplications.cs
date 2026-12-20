using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.LocalDrivingLicenseApplicationsDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessLocalDrivingLicenseApplications
{
    public static class clsLocalDrivingLicenseApplications
    {
        public static async Task<GenericResponse<List<LocalDrivingLicenseApplicationListDTO>>> SearchAsync(clsGenericSearch search)
        {
            return await DataHelper.ExecuteListAsync<LocalDrivingLicenseApplicationListDTO>(
                "sp_SearchLocalDrivingLicenseApplications", search);
        }

        public static async Task<GenericResponse<LocalDrivingLicenseApplicationDetailsDTO>> GetByIDAsync(int localDrivingLicenseApplicationID)
        {
            return await DataHelper.ExecuteSingleRowAsync<LocalDrivingLicenseApplicationDetailsDTO>("sp_GetLocalDrivingLicenseApplicationByID", localDrivingLicenseApplicationID);
        }

        public static async Task<GenericResponse<int>> AddAsync(AddLocalDrivingLicenseApplicationDTO application)
        {
            return await DataHelper.ExecuteScalarAsync<int>("sp_AddNewLocalDrivingLicenseApplication", application);
        }

        public static async Task<GenericResponse<int>> UpdateAsync(UpdateLocalDrivingLicenseApplicationDTO application)
        {
            return await DataHelper.ExecuteNonQueryAsync("sp_UpdateLocalDrivingLicenseApplication", application);
        }
    }
}
