using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessApplicationTypes
{
    public static class clsApplicationTypes
    {
        public static GenericResponse<List<ApplicationTypeDTO>> GetAll()
        {
            return DataHelper.ExecuteList<ApplicationTypeDTO>("sp_GetAllApplicationTypes");
        }

        public static GenericResponse<ApplicationTypeDTO> GetByID(enApplicationType type)
        {
            return DataHelper.ExecuteSingleRow<ApplicationTypeDTO>("sp_GetApplicationTypeByID", (int)type);
        }

        public static GenericResponse<int> Update(ApplicationTypeDTO type)
        {
            if (string.IsNullOrWhiteSpace(type.ApplicationTypeTitle))
                return GenericResponse<int>.Fail("The title is required.");

            return DataHelper.ExecuteNonQuery("sp_UpdateApplicationType", type);
        }
    }
}
