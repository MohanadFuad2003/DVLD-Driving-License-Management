using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.LicenseClassesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessLicenseClasses
{
    public static class clsLicenseClasses
    {
        public static GenericResponse<List<LicenseClassDTO>> GetAll()
        {
            return DataHelper.ExecuteList<LicenseClassDTO>("sp_GetAllLicenseClasses");
        }

        public static GenericResponse<LicenseClassDTO> GetByID(int licenseClassID)
        {
            return DataHelper.ExecuteSingleRow<LicenseClassDTO>("sp_GetLicenseClassByID", licenseClassID);
        }

        public static GenericResponse<int> Update(UpdateLicenseClassDTO licenseClass)
        {
            return DataHelper.ExecuteNonQuery("sp_UpdateLicenseClass", licenseClass);
        }
    }
}
