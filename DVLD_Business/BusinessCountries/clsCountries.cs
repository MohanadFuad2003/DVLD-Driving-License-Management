using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.CountryDTOs;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessCountries
{
    public static class clsCountries
    {
        public static async Task<GenericResponse<List<CountryListDTO>>> GetAllAsync()
        {
            return await DataHelper.ExecuteListAsync<CountryListDTO>("sp_GetAllCountries");
        }
    }
}
