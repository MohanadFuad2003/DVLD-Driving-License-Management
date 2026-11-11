using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericID;
using DVLD_Domain.Responses;

namespace DVLD_Business.BusinessPersons
{
    public static class clsDeletePerson
    {
        public static GenericResponse<string> DeletePerson(int personID)
        {
            if (personID <= 0)
            {
                return GenericResponse<string>.Fail( "Invalid person ID.");
            }

            clsGenericID requestID = new clsGenericID { ID = personID };

            return DataHelper.ExecuteScalar<string, clsGenericID>( "sp_DeletePerson", requestID);
        }
    }
}