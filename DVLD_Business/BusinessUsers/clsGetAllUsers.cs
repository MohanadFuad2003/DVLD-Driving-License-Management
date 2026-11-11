using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.Responses;
using DVLD_Domain.UserDTO;
using System.Collections.Generic;

namespace DVLD_Business.BusinessUsers
{
    public static class clsGetAllUsers
    {
        public static GenericResponse<List<UserListDTO>> GetAllUsers()
        {
            return DataHelper.ExecuteList<UserListDTO>("sp_GetAllUsers");
        }
    }
}
