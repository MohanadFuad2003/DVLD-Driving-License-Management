using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.Responses;
using DVLD_Domain.UserDTO;

namespace DVLD_Business.BusinessUsers
{
    public static class clsUserPersonLink
    {
        public static GenericResponse<bool> IsPersonUsedByAnotherUser(int personID, int userID)
        {
            if (personID <= 0)
                return GenericResponse<bool>.Fail("Please select a valid person.");

            if (userID != -1 && userID <= 0)
                return GenericResponse<bool>.Fail("Invalid User ID.");

            PersonUserLinkDTO request = new PersonUserLinkDTO{PersonID = personID,UserID = userID };

            var response = DataHelper.ExecuteScalar<int, PersonUserLinkDTO>("sp_IsPersonUsedByAnotherUser", request);
            if (!response.IsSuccess)
                return GenericResponse<bool>.Fail(response.OutputMessage);

            return GenericResponse<bool>.Success(response.Data == 1);
        }
    }
}
