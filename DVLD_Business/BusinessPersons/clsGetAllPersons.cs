using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.PeopleDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessPersons
{
    public  static class clsGetAllPersons
    {
        public static GenericResponse<List<PersonListDTO>> GetAllPersons()
        {
            return DataHelper.ExecuteList<PersonListDTO>("sp_GetAllPeople");
        }
    }
}
