using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericID;
using DVLD_Domain.Responses;
using DVLD_Domain.TestTypesDTO;
using System.Collections.Generic;

namespace DVLD_Business.BusinessTestTypes
{
    public static class clsTestTypes
    {
        public static GenericResponse<List<TestTypeDTO>> GetAllTestTypes()
        {
            return DataHelper.ExecuteList<TestTypeDTO>("sp_GetAllTestTypes");
        }

        public static GenericResponse<TestTypeDTO> GetTestTypeByID(int id)
        {
            if (id <= 0)
                return GenericResponse<TestTypeDTO>.Fail("Invalid Test Type ID.");

            return DataHelper.ExecuteSingleRow<TestTypeDTO>(
                "sp_GetTestTypeByID", new clsGenericID { ID = id });
        }

        public static GenericResponse<int> UpdateTestType(TestTypeDTO type)
        {
            if (type == null)
                return GenericResponse<int>.Fail("Test type data is required.");
            if (type.TestTypeID <= 0)
                return GenericResponse<int>.Fail("Invalid Test Type ID.");
            if (string.IsNullOrWhiteSpace(type.TestTypeTitle))
                return GenericResponse<int>.Fail("Title is required.");
            if (string.IsNullOrWhiteSpace(type.TestTypeDescription))
                return GenericResponse<int>.Fail("Description is required.");

            type.TestTypeTitle = type.TestTypeTitle.Trim();
            type.TestTypeDescription = type.TestTypeDescription.Trim();
            if (type.TestTypeTitle.Length > 100)
                return GenericResponse<int>.Fail("Title cannot exceed 100 characters.");
            if (type.TestTypeDescription.Length > 500)
                return GenericResponse<int>.Fail("Description cannot exceed 500 characters.");
            if (type.TestTypeFees < 0 || type.TestTypeFees > 214748.3647m ||
                decimal.Round(type.TestTypeFees, 4) != type.TestTypeFees)
                return GenericResponse<int>.Fail("Enter a valid non-negative fee (up to 4 decimal places).");

            return DataHelper.ExecuteNonQuery("sp_UpdateTestType", type);
        }
    }
}
