using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.Responses;
using DVLD_Domain.UserDTO;
using System.Collections.Generic;

namespace DVLD_Business.BusinessUsers
{
    public static class clsSearchUsers
    {
        public static GenericResponse<List<UserListDTO>> SearchUsers(SearchUsersDTO searchData)
        {
            if (searchData == null)
                return GenericResponse<List<UserListDTO>>.Fail("Search data cannot be null.");

            if (string.IsNullOrWhiteSpace(searchData.FilterBy) ||
                string.IsNullOrWhiteSpace(searchData.SearchValue))
            {
                return GenericResponse<List<UserListDTO>>
                    .Fail("Filter and search value are required.");
            }

            searchData.FilterBy = searchData.FilterBy.Trim();
            searchData.SearchValue = searchData.SearchValue.Trim();

            return DataHelper.ExecuteList<UserListDTO, SearchUsersDTO>(
                "sp_SearchUsers", searchData);
        }
    }
}
