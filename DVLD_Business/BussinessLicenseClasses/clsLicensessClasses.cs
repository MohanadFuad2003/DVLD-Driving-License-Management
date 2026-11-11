using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.LicenseClassesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BussinessLicenseClasses
{
    public class clsLicensessClasses
    {
        public static GenericResponse<List<LicenseClassesGetAllDTO>> GetAllLicenseClasses()
        {
            return DataHelper.ExecuteList<LicenseClassesGetAllDTO>("sp_GetAllLicenseClasses");
        }
    }
}
