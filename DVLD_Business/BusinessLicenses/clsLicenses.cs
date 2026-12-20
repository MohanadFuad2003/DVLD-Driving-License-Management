using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.LicensesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessLicenses
{
    public static class clsLicenses
    {
        public static async Task<GenericResponse<LicenseDetailsDTO>> GetByIDAsync(int licenseID)
        {
            return await DataHelper.ExecuteSingleRowAsync<LicenseDetailsDTO>("sp_GetLicenseByID", licenseID);
        }

        public static async Task<GenericResponse<List<LicenseListDTO>>> GetPersonLicensesAsync(int personID)
        {
            return await DataHelper.ExecuteListAsync<LicenseListDTO>("sp_GetPersonLicenses", new { ID = personID });
        }

        // Issues the license of a passed application (first time or renew). Returns the new license ID.
        public static async Task<GenericResponse<int>> IssueAsync(IssueLicenseDTO license)
        {
            return await DataHelper.ExecuteScalarAsync<int>("sp_IssueDrivingLicense", license);
        }

        // Returns the ID of the renew application, which needs the vision test.
        public static async Task<GenericResponse<int>> AddRenewApplicationAsync(LicenseServiceDTO service)
        {
            return await DataHelper.ExecuteScalarAsync<int>("sp_AddRenewLicenseApplication", service);
        }

        // Returns the new license ID.
        public static async Task<GenericResponse<int>> ReplaceAsync(ReplaceLicenseDTO replacement)
        {
            return await DataHelper.ExecuteScalarAsync<int>("sp_ReplaceLicense", replacement);
        }
    }
}
