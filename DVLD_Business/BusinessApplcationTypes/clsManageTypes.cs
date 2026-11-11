using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.ApplicationTypesDTO;
using DVLD_Domain.GenericID;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessApplcationTypes
{
    public class clsManageTypes
    {
        public static GenericResponse<List<ApplicationTypesListDTO>> GetAllManageTypes()
        {
            return DataHelper.ExecuteList<ApplicationTypesListDTO>("sp_GetAllManageAppTypes");
        }

        public static GenericResponse<ApplicationTypesListDTO> GetApplicationTypeByID(int id)
        {
            if (id <= 0)
                return GenericResponse<ApplicationTypesListDTO>.Fail("Invalid Application Type ID.");

            return DataHelper.ExecuteSingleRow<ApplicationTypesListDTO>("sp_GetApplicationTypeByID", new clsGenericID { ID = id });
        }

        public static GenericResponse<int> UpdateApplicationType(UpdateApplicationTypeDTO type)
        {
            if (type == null)
                return GenericResponse<int>.Fail("Application type data is required.");
            if (type.ApplicationTypeID <= 0)
                return GenericResponse<int>.Fail("Invalid Application Type ID.");
            if (string.IsNullOrWhiteSpace(type.ApplicationTypeTitle))
                return GenericResponse<int>.Fail("Title is required.");

            type.ApplicationTypeTitle = type.ApplicationTypeTitle.Trim();
            if (type.ApplicationTypeTitle.Length > 150)
                return GenericResponse<int>.Fail("Title cannot exceed 150 characters.");
            if (type.ApplicationFees < 0 || type.ApplicationFees > 214748.3647m ||
                decimal.Round(type.ApplicationFees, 4) != type.ApplicationFees)
                return GenericResponse<int>.Fail("Enter a valid non-negative fee (up to 4 decimal places).");

            return DataHelper.ExecuteNonQuery("sp_UpdateApplicationType", type);
        }
    }
}
