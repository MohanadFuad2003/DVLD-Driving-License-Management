using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericID;
using DVLD_Domain.Responses;

namespace DVLD_Business.BusinessUsers
{
    public static class clsDeleteUser
    {
        public static GenericResponse<int> DeleteUser(int userID)
        {
            if (userID <= 0)
                return GenericResponse<int>.Fail("Invalid User ID.");

            clsGenericID requestID = new clsGenericID { ID = userID };

            return DataHelper.ExecuteNonQuery<clsGenericID>( "sp_DeleteUser", requestID);
        }
    }
}