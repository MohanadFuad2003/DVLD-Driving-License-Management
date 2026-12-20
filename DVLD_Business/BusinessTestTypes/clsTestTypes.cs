using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.Responses;
using DVLD_Domain.TestTypesDTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessTestTypes
{
    public static class clsTestTypes
    {
        public static async Task<GenericResponse<List<TestTypeDTO>>> GetAllAsync()
        {
            return await DataHelper.ExecuteListAsync<TestTypeDTO>("sp_GetAllTestTypes");
        }

        public static async Task<GenericResponse<TestTypeDTO>> GetByIDAsync(int testTypeID)
        {
            return await DataHelper.ExecuteSingleRowAsync<TestTypeDTO>("sp_GetTestTypeByID", testTypeID);
        }

        public static async Task<GenericResponse<int>> UpdateAsync(UpdateTestTypeDTO type)
        {
            return await DataHelper.ExecuteNonQueryAsync("sp_UpdateTestType", type);
        }
    }
}
