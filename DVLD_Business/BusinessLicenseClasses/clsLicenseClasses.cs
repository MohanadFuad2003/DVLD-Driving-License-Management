using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.LicenseClassesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessLicenseClasses
{
    public static class clsLicenseClasses
    {
        public static async Task<GenericResponse<List<LicenseClassDTO>>> GetAllAsync()
        {
            return await DataHelper.ExecuteListAsync<LicenseClassDTO>("sp_GetAllLicenseClasses");
        }

        public static async Task<GenericResponse<LicenseClassDTO>> GetByIDAsync(int licenseClassID)
        {
            return await DataHelper.ExecuteSingleRowAsync<LicenseClassDTO>("sp_GetLicenseClassByID", licenseClassID);
        }

        public static async Task<GenericResponse<int>> UpdateAsync(UpdateLicenseClassDTO licenseClass)
        {
            return await DataHelper.ExecuteNonQueryAsync("sp_UpdateLicenseClass", licenseClass);
        }
    }
}
