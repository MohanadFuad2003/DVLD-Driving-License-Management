using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericID;
using DVLD_Domain.Responses;
using DVLD_Domain.UserDTO;

namespace DVLD_Business.BusinessUsers
{
    public static class clsUserPassword
    {
        public static GenericResponse<string> GetUserPassword(int userID)
        {
            if (userID <= 0)
                return GenericResponse<string>.Fail("Invalid User ID.");

            return DataHelper.ExecuteScalar<string, clsGenericID>("sp_GetUserPasswordByID",new clsGenericID { ID = userID });
        }

        public static GenericResponse<int> ChangeUserPassword(ChangePasswordDTO request)
        {
            if (request == null)
                return GenericResponse<int>.Fail("Request cannot be null.");

            if (request.UserID <= 0)
                return GenericResponse<int>.Fail("Invalid User ID.");

            if (string.IsNullOrWhiteSpace(request.NewPassword))
                return GenericResponse<int>.Fail("New Password is required.");

            if (request.NewPassword.Length > 20)
                return GenericResponse<int>.Fail("Password cannot exceed 20 characters.");

            return DataHelper.ExecuteNonQuery<ChangePasswordDTO>("sp_UpdateUserPassword", request);
        }
    }
}
