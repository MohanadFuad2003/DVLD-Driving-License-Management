using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.DetainedLicensesDTO;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.LicensesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessDetainedLicenses
{
    public static class clsDetainedLicenses
    {
        public static async Task<GenericResponse<List<DetainedLicenseListDTO>>> SearchAsync(clsGenericSearch search)
        {
            return await DataHelper.ExecuteListAsync<DetainedLicenseListDTO>("sp_SearchDetainedLicenses", search);
        }

        // The open detention of the license.
        public static async Task<GenericResponse<DetainDetailsDTO>> GetByLicenseIDAsync(int licenseID)
        {
            return await DataHelper.ExecuteSingleRowAsync<DetainDetailsDTO>("sp_GetDetainByLicenseID", licenseID);
        }

        // Returns the detain ID.
        public static async Task<GenericResponse<int>> DetainAsync(DetainLicenseDTO detain)
        {
            if (string.IsNullOrWhiteSpace(detain.DetainReason))
                return GenericResponse<int>.Fail("The detain reason is required.");

            return await DataHelper.ExecuteScalarAsync<int>("sp_DetainLicense", detain);
        }

        // Returns the release application ID.
        public static async Task<GenericResponse<int>> ReleaseAsync(LicenseServiceDTO service)
        {
            return await DataHelper.ExecuteScalarAsync<int>("sp_ReleaseDetainedLicense", service);
        }
    }
}
