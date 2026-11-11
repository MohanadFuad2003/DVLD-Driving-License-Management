
using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.Responses;
using DVLD_Domain.UserDTO;

namespace DVLD_Business.BusinessUsers
{
    public static class clsAddNewUser
    {
        public static GenericResponse<int> AddNewUser(UserDTO user)
        {
            if (user == null)
                return GenericResponse<int>.Fail("User data is required.");

            if (user.PersonID <= 0)
                return GenericResponse<int>.Fail("Invalid Person ID.");

            if (string.IsNullOrWhiteSpace(user.UserName))
                return GenericResponse<int>.Fail("User Name is required.");

            user.UserName = user.UserName.Trim();

            if (user.UserName.Length > 20)
                return GenericResponse<int>.Fail("User Name cannot exceed 20 characters.");

            if (string.IsNullOrWhiteSpace(user.Password))
                return GenericResponse<int>.Fail("Password is required.");

            if (user.Password.Length > 20)
                return GenericResponse<int>.Fail("Password cannot exceed 20 characters.");

            var response = DataHelper.ExecuteScalar<int, UserDTO>("sp_AddNewUser", user);
            if (!response.IsSuccess)
                return response;

            if (response.Data <= 0)
                return GenericResponse<int>.Fail("User could not be added. Please try again.");

            return response;
        }
    }
}
