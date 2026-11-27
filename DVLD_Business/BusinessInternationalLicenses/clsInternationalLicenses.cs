using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.InternationalLicensesDTO;
using DVLD_Domain.LicensesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessInternationalLicenses
{
    public static class clsInternationalLicenses
    {
        public static GenericResponse<List<InternationalLicenseListDTO>> Search(clsGenericSearch search)
        {
            return DataHelper.ExecuteList<InternationalLicenseListDTO>("sp_SearchInternationalLicenses", search);
        }

        public static GenericResponse<InternationalLicenseDetailsDTO> GetByID(int internationalLicenseID)
        {
            return DataHelper.ExecuteSingleRow<InternationalLicenseDetailsDTO>("sp_GetInternationalLicenseByID", internationalLicenseID);
        }

        // Returns the international license ID.
        public static GenericResponse<int> Issue(LicenseServiceDTO service)
        {
            return DataHelper.ExecuteScalar<int>("sp_IssueInternationalLicense", service);
        }
    }
}
