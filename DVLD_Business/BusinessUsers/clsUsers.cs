using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.LoginDTO;
using DVLD_Domain.Responses;
using DVLD_Domain.UserDTO;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace DVLD_Business.BusinessUsers
{
    public static class clsUsers
    {
        // The database keeps the SHA-256 hash of the password, never the password itself.
        private static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.Unicode.GetBytes(password));
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }

        // Returns the ID of the logged in user.
        public static GenericResponse<int> Login(LoginDTO login)
        {
            if (string.IsNullOrWhiteSpace(login.UserName) || string.IsNullOrEmpty(login.Password))
                return GenericResponse<int>.Fail("Please enter the user name and the password.");

            var hashedLogin = new LoginDTO(login.UserName, HashPassword(login.Password));
            return DataHelper.ExecuteScalar<int>("sp_Login", hashedLogin);
        }

        public static GenericResponse<List<UserListDTO>> Search(clsGenericSearch search)
        {
            return DataHelper.ExecuteList<UserListDTO>("sp_SearchUsers", search);
        }

        public static GenericResponse<UserDetailsDTO> GetByID(int userID)
        {
            return DataHelper.ExecuteSingleRow<UserDetailsDTO>("sp_GetUserByID", userID);
        }

        public static GenericResponse<int> Add(UserDTO user)
        {
            if (string.IsNullOrWhiteSpace(user.UserName) || string.IsNullOrEmpty(user.Password))
                return GenericResponse<int>.Fail("The user name and the password are required.");

            var hashedUser = new UserDTO
            {
                PersonID = user.PersonID,
                UserName = user.UserName,
                Password = HashPassword(user.Password),
                IsActive = user.IsActive
            };
            return DataHelper.ExecuteScalar<int>("sp_AddNewUser", hashedUser);
        }

        public static GenericResponse<int> Update(UpdateUserDTO user)
        {
            if (string.IsNullOrWhiteSpace(user.UserName))
                return GenericResponse<int>.Fail("The user name is required.");

            return DataHelper.ExecuteNonQuery("sp_UpdateUser", user);
        }

        public static GenericResponse<int> ChangePassword(ChangePasswordDTO request)
        {
            if (string.IsNullOrEmpty(request.NewPassword))
                return GenericResponse<int>.Fail("The new password is required.");

            var hashedRequest = new ChangePasswordDTO
            {
                UserID = request.UserID,
                CurrentPassword = HashPassword(request.CurrentPassword ?? ""),
                NewPassword = HashPassword(request.NewPassword)
            };
            return DataHelper.ExecuteNonQuery("sp_UpdateUserPassword", hashedRequest);
        }

        // actionByUserID is the logged in user: nobody can delete his own account.
        public static GenericResponse<int> Delete(int userID, int actionByUserID)
        {
            return DataHelper.ExecuteNonQuery("sp_DeleteUser", new { ID = userID, ActionByUserID = actionByUserID });
        }
    }
}
