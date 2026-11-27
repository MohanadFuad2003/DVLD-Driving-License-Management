using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.CountryDTOs;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessCountries
{
    public static class clsCountries
    {
        public static GenericResponse<List<CountryListDTO>> GetAll()
        {
            return DataHelper.ExecuteList<CountryListDTO>("sp_GetAllCountries");
        }
    }
}
