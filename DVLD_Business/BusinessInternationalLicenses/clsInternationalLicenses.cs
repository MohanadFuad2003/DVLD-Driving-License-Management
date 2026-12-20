using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.InternationalLicensesDTO;
using DVLD_Domain.LicensesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessInternationalLicenses
{
    public static class clsInternationalLicenses
    {
        public static async Task<GenericResponse<List<InternationalLicenseListDTO>>> SearchAsync(clsGenericSearch search)
        {
            return await DataHelper.ExecuteListAsync<InternationalLicenseListDTO>("sp_SearchInternationalLicenses", search);
        }

        public static async Task<GenericResponse<InternationalLicenseDetailsDTO>> GetByIDAsync(int internationalLicenseID)
        {
            return await DataHelper.ExecuteSingleRowAsync<InternationalLicenseDetailsDTO>("sp_GetInternationalLicenseByID", internationalLicenseID);
        }

        // Returns the international license ID.
        public static async Task<GenericResponse<int>> IssueAsync(LicenseServiceDTO service)
        {
            return await DataHelper.ExecuteScalarAsync<int>("sp_IssueInternationalLicense", service);
        }
    }
}
