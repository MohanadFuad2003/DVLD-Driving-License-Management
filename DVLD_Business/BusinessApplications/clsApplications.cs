using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.ApplicationsDTO;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessApplications
{
    public static class clsApplications
    {
        public static async Task<GenericResponse<List<ApplicationListDTO>>> SearchAsync(clsGenericSearch search)
        {
            return await DataHelper.ExecuteListAsync<ApplicationListDTO>("sp_SearchApplications", search);
        }

        public static async Task<GenericResponse<ApplicationDetailsDTO>> GetByIDAsync(int applicationID)
        {
            return await DataHelper.ExecuteSingleRowAsync<ApplicationDetailsDTO>("sp_GetApplicationByID", applicationID);
        }

        public static async Task<GenericResponse<int>> CancelAsync(int applicationID)
        {
            return await DataHelper.ExecuteNonQueryAsync("sp_CancelApplication", new { ID = applicationID });
        }
    }
}
