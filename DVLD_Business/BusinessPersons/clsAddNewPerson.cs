using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.PeopleDTO;
using DVLD_Domain.Responses;

namespace DVLD_Business.BusinessPersons
{
    public static class clsAddNewPerson
    {
        public static GenericResponse<bool>IsNationalNoExists(NationalNoDTO national)
        {
            if (national == null)
            {
                return GenericResponse<bool>.Fail("National number data is required.");
            }

            if (string.IsNullOrWhiteSpace(national.NationalNo))
            {
                return GenericResponse<bool>.Fail("National No is required.");
            }

            national.NationalNo =national.NationalNo.Trim();

            GenericResponse<int> response = DataHelper.ExecuteScalar<int, NationalNoDTO>("sp_IsNationalNoExists",national);

            if (!response.IsSuccess)
            {
                return GenericResponse<bool>.Fail(response.OutputMessage);
            }

            return GenericResponse<bool>.Success(response.Data == 1);
        }

        public static GenericResponse<int>AddNewPerson(AddNewPersonDTO person){

            string validationError =clsPersonValidation.ValidateAndNormalize(person);

            if (validationError != null)
            {
                return GenericResponse<int>.Fail(validationError);
            }

            var response = DataHelper.ExecuteScalar<int, AddNewPersonDTO>("sp_AddNewPerson", person);
            if (!response.IsSuccess)
                return response;

            if (response.Data <= 0)
                return GenericResponse<int>.Fail("Person could not be added. Please try again.");

            return response;
        }
    }
}