using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessApplicationTypes
{
    public static class clsApplicationTypes
    {
        public static async Task<GenericResponse<List<ApplicationTypeDTO>>> GetAllAsync()
        {
            return await DataHelper.ExecuteListAsync<ApplicationTypeDTO>("sp_GetAllApplicationTypes");
        }

        public static async Task<GenericResponse<ApplicationTypeDTO>> GetByIDAsync(enApplicationType type)
        {
            return await DataHelper.ExecuteSingleRowAsync<ApplicationTypeDTO>("sp_GetApplicationTypeByID", (int)type);
        }

        public static async Task<GenericResponse<int>> UpdateAsync(ApplicationTypeDTO type)
        {
            if (string.IsNullOrWhiteSpace(type.ApplicationTypeTitle))
                return GenericResponse<int>.Fail("The title is required.");

            return await DataHelper.ExecuteNonQueryAsync("sp_UpdateApplicationType", type);
        }
    }
}
