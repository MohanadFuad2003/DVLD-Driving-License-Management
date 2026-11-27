using DVLD_DataAccsess.DataHelper;
using DVLD_Domain.GenericSearch;
using DVLD_Domain.PeopleDTO;
using DVLD_Domain.Responses;
using System.Collections.Generic;

namespace DVLD_Business.BusinessPeople
{
    public static class clsPeople
    {
        public static GenericResponse<List<PersonListDTO>> Search(clsGenericSearch search)
        {
            return DataHelper.ExecuteList<PersonListDTO>("sp_SearchPeople", search);
        }

        public static GenericResponse<PersonDetailsDTO> GetByID(int personID)
        {
            return DataHelper.ExecuteSingleRow<PersonDetailsDTO>("sp_GetPersonByID", personID);
        }

        // Returns 0 when the national number is not found.
        public static GenericResponse<int> GetPersonIDByNationalNo(string nationalNo)
        {
            return DataHelper.ExecuteScalar<int>("sp_GetPersonIDByNationalNo",
                new { NationalNo = nationalNo });
        }

        public static GenericResponse<int> Add(PersonDTO person)
        {
            if (!HasRequiredFields(person))
                return GenericResponse<int>.Fail(RequiredFieldsMessage);

            return DataHelper.ExecuteScalar<int>("sp_AddNewPerson", person);
        }

        public static GenericResponse<int> Update(UpdatePersonDTO person)
        {
            if (!HasRequiredFields(person))
                return GenericResponse<int>.Fail(RequiredFieldsMessage);

            return DataHelper.ExecuteNonQuery("sp_UpdatePerson", person);
        }

        // Returns the image file name of the deleted person, so the image can be removed.
        public static GenericResponse<string> Delete(int personID)
        {
            return DataHelper.ExecuteScalar<string>("sp_DeletePerson", new { ID = personID });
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
