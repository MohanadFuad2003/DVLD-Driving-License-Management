using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericID;
using DVLD_Domain.PeopleDTO;
using DVLD_Domain.Responses;

namespace DVLD_Business.BusinessPersons
{
    public static class clsUpdateAndGetByIdPerson
    {
        public static GenericResponse<bool>IsNationalNoExistsForUpdate(NationalNoForUpdateDTO national) {
            if (national == null)
            {
                return GenericResponse<bool>.Fail("National number data is required.");
            }

            if (national.PersonID <= 0)
            {
                return GenericResponse<bool>.Fail("Invalid Person ID.");
            }

            if (string.IsNullOrWhiteSpace(national.NationalNo))
            {
                return GenericResponse<bool>.Fail("National No is required.");
            }

            national.NationalNo = national.NationalNo.Trim();

            GenericResponse<int> response = DataHelper.ExecuteScalar <int, NationalNoForUpdateDTO>("sp_IsNationalNoExistsForUpdate",national);

            if (!response.IsSuccess)
            {
                return GenericResponse<bool>.Fail(response.OutputMessage);
            }

            return GenericResponse<bool>.Success(response.Data == 1);
        }

        public static GenericResponse<UpdatePersonDTO>GetPersonByID(int personID) {
            if (personID <= 0)
            {
                return GenericResponse<UpdatePersonDTO>.Fail("Invalid Person ID.");
            }

            clsGenericID requestID =new clsGenericID{ ID = personID };

            return DataHelper.ExecuteSingleRow<UpdatePersonDTO>("sp_GetPersonByID",requestID);
        }

        public static GenericResponse<int> UpdatePerson(UpdatePersonDTO person)
        {
            if (person == null)
            {
                return GenericResponse<int>.Fail("Person data is required.");
            }

            if (person.PersonID <= 0)
            {
                return GenericResponse<int>.Fail("Invalid Person ID.");
            }

            string validationError = clsPersonValidation.ValidateAndNormalize(person);

            if (validationError != null)
            {
                return GenericResponse<int>.Fail(validationError);
            }

            return DataHelper.ExecuteNonQuery<UpdatePersonDTO>("sp_UpdatePerson",person);
        }
    }
}