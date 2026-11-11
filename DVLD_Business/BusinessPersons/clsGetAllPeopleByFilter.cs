using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.PeopleDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessPersons
{
    public static class clsGetAllPeopleByFilter
    {
        public static GenericResponse<List<PersonListDTO>> GetAllPeopleByFilter(string filterBy, string searchValue)
        {
            if (string.IsNullOrWhiteSpace(filterBy) || string.IsNullOrWhiteSpace(searchValue))
            {
                return GenericResponse<List<PersonListDTO>>.Fail("FilterBy and SearchValue cannot be null or empty.");
            }

            SearchPeopleDTO searchData = new SearchPeopleDTO{FilterBy = filterBy.Trim(),SearchValue = searchValue.Trim() };

            return DataHelper.ExecuteList<PersonListDTO, SearchPeopleDTO>("sp_SearchPeople", searchData);
        }
    }
}
