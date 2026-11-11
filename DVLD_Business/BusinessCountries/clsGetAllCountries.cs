using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.CountryDTOs;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessCountries
{
    public static class clsGetAllCountries
    {

        public static GenericResponse<List<CountryListDTO>> GetAllCountries()
        {
         


            return DataHelper.ExecuteList<CountryListDTO>("sp_GetAllCountries");    



        }
    }
}
