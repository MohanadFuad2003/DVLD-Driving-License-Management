using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.DetainedLicensesDTO;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.LicensesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessDetainedLicenses
{
    public static class clsDetainedLicenses
    {
        public static GenericResponse<List<DetainedLicenseListDTO>> Search(clsGenericSearch search)
        {
            return DataHelper.ExecuteList<DetainedLicenseListDTO>("sp_SearchDetainedLicenses", search);
        }

        // The open detention of the license.
        public static GenericResponse<DetainDetailsDTO> GetByLicenseID(int licenseID)
        {
            return DataHelper.ExecuteSingleRow<DetainDetailsDTO>("sp_GetDetainByLicenseID", licenseID);
        }

        // Returns the detain ID.
        public static GenericResponse<int> Detain(DetainLicenseDTO detain)
        {
            if (string.IsNullOrWhiteSpace(detain.DetainReason))
                return GenericResponse<int>.Fail("The detain reason is required.");

            return DataHelper.ExecuteScalar<int>("sp_DetainLicense", detain);
        }

        // Returns the release application ID.
        public static GenericResponse<int> Release(LicenseServiceDTO service)
        {
            return DataHelper.ExecuteScalar<int>("sp_ReleaseDetainedLicense", service);
        }
    }
}
