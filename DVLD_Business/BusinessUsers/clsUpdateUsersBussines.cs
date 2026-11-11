
using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.Responses;
using DVLD_Domain.UserDTO;

namespace DVLD_Business.BusinessUsers
{
    public static class clsUpdateUsersBussines
    {
        public static GenericResponse<int> UpdateUser(UpdateUserDTO user)
        {
            if (user == null)
                return GenericResponse<int>.Fail("User data is required.");

            if (user.UserID <= 0)
                return GenericResponse<int>.Fail("Invalid User ID.");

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

            return DataHelper.ExecuteNonQuery<UpdateUserDTO>("sp_UpdateUser", user);
        }
    }
}
