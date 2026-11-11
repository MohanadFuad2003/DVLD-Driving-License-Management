using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericID;
using DVLD_Domain.Responses;
using DVLD_Domain.UserDTO;

namespace DVLD_Business.BusinessUsers
{
    public static class clsGetUserByID
    {
        public static GenericResponse<UserDetailsDTO> GetUserByID(int userID)
        {
            if (userID <= 0)
                return GenericResponse<UserDetailsDTO>.Fail("Invalid User ID.");

            clsGenericID requestID = new clsGenericID { ID = userID };

            return DataHelper.ExecuteSingleRow<UserDetailsDTO>(
                "sp_GetUserByID", requestID);
        }
    }
}
