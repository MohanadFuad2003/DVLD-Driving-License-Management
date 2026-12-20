using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.PeopleDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Business.BusinessPeople
{
    public static class clsPeople
    {
        public static async Task<GenericResponse<List<PersonListDTO>>> SearchAsync(clsGenericSearch search)
        {
            return await DataHelper.ExecuteListAsync<PersonListDTO>("sp_SearchPeople", search);
        }

        public static async Task<GenericResponse<PersonDetailsDTO>> GetByIDAsync(int personID)
        {
            return await DataHelper.ExecuteSingleRowAsync<PersonDetailsDTO>("sp_GetPersonByID", personID);
        }

        // Returns 0 when the national number is not found.
        public static async Task<GenericResponse<int>> GetPersonIDByNationalNoAsync(string nationalNo)
        {
            return await DataHelper.ExecuteScalarAsync<int>("sp_GetPersonIDByNationalNo",
                new { NationalNo = nationalNo });
        }

        public static async Task<GenericResponse<int>> AddAsync(PersonDTO person)
        {
            if (!HasRequiredFields(person))
                return GenericResponse<int>.Fail(RequiredFieldsMessage);

            return await DataHelper.ExecuteScalarAsync<int>("sp_AddNewPerson", person);
        }

        public static async Task<GenericResponse<int>> UpdateAsync(UpdatePersonDTO person)
        {
            if (!HasRequiredFields(person))
                return GenericResponse<int>.Fail(RequiredFieldsMessage);

            return await DataHelper.ExecuteNonQueryAsync("sp_UpdatePerson", person);
        }

        // Returns the image file name of the deleted person, so the image can be removed.
        public static async Task<GenericResponse<string>> DeleteAsync(int personID)
        {
            return await DataHelper.ExecuteScalarAsync<string>("sp_DeletePerson", new { ID = personID });
        }

        private const string RequiredFieldsMessage =
            "National No, first, second and last name, phone and address are required.";

        private static bool HasRequiredFields(PersonDTO person)
        {
            return !string.IsNullOrWhiteSpace(person.NationalNo)
                && !string.IsNullOrWhiteSpace(person.FirstName)
                && !string.IsNullOrWhiteSpace(person.SecondName)
                && !string.IsNullOrWhiteSpace(person.LastName)
                && !string.IsNullOrWhiteSpace(person.Phone)
                && !string.IsNullOrWhiteSpace(person.Address);
        }
    }
}
