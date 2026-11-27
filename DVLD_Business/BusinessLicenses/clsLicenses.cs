using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.LicensesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessLicenses
{
    public static class clsLicenses
    {
        public static GenericResponse<LicenseDetailsDTO> GetByID(int licenseID)
        {
            return DataHelper.ExecuteSingleRow<LicenseDetailsDTO>("sp_GetLicenseByID", licenseID);
        }

        public static GenericResponse<List<LicenseListDTO>> GetPersonLicenses(int personID)
        {
            return DataHelper.ExecuteList<LicenseListDTO>("sp_GetPersonLicenses", new { ID = personID });
        }

        // Issues the license of a passed application (first time or renew). Returns the new license ID.
        public static GenericResponse<int> Issue(IssueLicenseDTO license)
        {
            return DataHelper.ExecuteScalar<int>("sp_IssueDrivingLicense", license);
        }

        // Returns the ID of the renew application, which needs the vision test.
        public static GenericResponse<int> AddRenewApplication(LicenseServiceDTO service)
        {
            return DataHelper.ExecuteScalar<int>("sp_AddRenewLicenseApplication", service);
        }

        // Returns the new license ID.
        public static GenericResponse<int> Replace(ReplaceLicenseDTO replacement)
        {
            return DataHelper.ExecuteScalar<int>("sp_ReplaceLicense", replacement);
        }
    }
}
