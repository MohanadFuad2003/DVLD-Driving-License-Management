using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.LoginDTO;
using DVLD_Domain.Responses;

namespace DVLD_Business.BusinessLogin
{
    public static class clsLogin
    {
        public static GenericResponse<int> ValidateLogin(LoginDTO login)
        {
            if (login == null)
            {
                return GenericResponse<int>.Fail("Login data is required.");
            }

            if (string.IsNullOrWhiteSpace(login.UserName))
            {
                return GenericResponse<int>.Fail("User name is required.");
            }

            if (string.IsNullOrWhiteSpace(login.Password))
            {
                return GenericResponse<int>.Fail("Password is required.");
            }
            var response = DataHelper.ExecuteScalar<int, LoginDTO>("sp_Login", login);
            if (!response.IsSuccess)
                return response;

            if (response.Data <= 0)
                return GenericResponse<int>.Fail("Unable to sign in. Please try again.");

            return response;
        }
    }
}