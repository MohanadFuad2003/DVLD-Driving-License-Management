using DVLD_Domain.PeopleDTO;
using System;
using System.Net.Mail;

namespace DVLD_Business.BusinessPersons
{
    internal static class clsPersonValidation
    {
        private static string NullIfWhiteSpace(string value)
        {
            return string.IsNullOrWhiteSpace(value)? null: value.Trim();
        }

        public static string ValidateAndNormalize(PersonDTO person)
        {
            if (person == null)
                return "Person data is required.";

            if (string.IsNullOrWhiteSpace(person.NationalNo))
                return "National No is required.";

            if (string.IsNullOrWhiteSpace(person.FirstName))
                return "First Name is required.";

            if (string.IsNullOrWhiteSpace(person.SecondName))
                return "Second Name is required.";

            if (string.IsNullOrWhiteSpace(person.LastName))
                return "Last Name is required.";

            if (string.IsNullOrWhiteSpace(person.Address))
                return "Address is required.";

            if (string.IsNullOrWhiteSpace(person.Phone))
                return "Phone is required.";

            if (person.DateOfBirth > DateTime.Today.AddYears(-18))
                return "Person must be at least 18 years old.";

            if (person.Gendor != 0 && person.Gendor != 1)
                return "Invalid gender.";

            if (person.NationalityCountryID <= 0)
                return "Country is required.";


            person.NationalNo = person.NationalNo.Trim();
            person.FirstName = person.FirstName.Trim();
            person.SecondName = person.SecondName.Trim();
            person.LastName = person.LastName.Trim();
            person.Address = person.Address.Trim();
            person.Phone = person.Phone.Trim();

            person.ThirdName = NullIfWhiteSpace(person.ThirdName);
            person.Email = NullIfWhiteSpace(person.Email);
            person.ImagePath = NullIfWhiteSpace(person.ImagePath);


            if (person.NationalNo.Length > 20 || person.FirstName.Length > 20 ||
                person.SecondName.Length > 20 || person.LastName.Length > 20 ||
                (person.ThirdName != null && person.ThirdName.Length > 20))
                return "National No and names cannot exceed 20 characters.";

            if (person.Phone.Length > 20)
                return "Phone cannot exceed 20 characters.";

            if (person.Address.Length > 500)
                return "Address cannot exceed 500 characters.";

            if (person.Email != null && person.Email.Length > 50)
                return "Email cannot exceed 50 characters.";

            if (person.ImagePath != null && person.ImagePath.Length > 250)
                return "Image path cannot exceed 250 characters.";

            if (person.Email != null)
            {
                try
                {
                    new MailAddress(person.Email);
                }
                catch (FormatException)
                {
                    return "Invalid email format.";
                }
            }

            return null;
        }
    }
}