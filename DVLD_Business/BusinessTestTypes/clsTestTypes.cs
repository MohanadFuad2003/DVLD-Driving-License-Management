using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.Responses;
using DVLD_Domain.TestTypesDTO;
using System.Collections.Generic;

namespace DVLD_Business.BusinessTestTypes
{
    public static class clsTestTypes
    {
        public static GenericResponse<List<TestTypeDTO>> GetAll()
        {
            return DataHelper.ExecuteList<TestTypeDTO>("sp_GetAllTestTypes");
        }

        public static GenericResponse<TestTypeDTO> GetByID(int testTypeID)
        {
            return DataHelper.ExecuteSingleRow<TestTypeDTO>("sp_GetTestTypeByID", testTypeID);
        }

        public static GenericResponse<int> Update(UpdateTestTypeDTO type)
        {
            return DataHelper.ExecuteNonQuery("sp_UpdateTestType", type);
        }
    }
}
