using System;

namespace DVLD_Domain.PeopleDTO
{
    public class AddNewPersonDTO : PersonDTO
    {
        public AddNewPersonDTO()
        {
        }

        public AddNewPersonDTO(string nationalNo,string firstName,string secondName,string thirdName,string lastName,DateTime dateOfBirth,
            byte gendor,string address,string phone,string email,int nationalityCountryID,string imagePath)
        {
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gendor = gendor;
            Address = address;
            Phone = phone;
            Email = email;
            NationalityCountryID = nationalityCountryID;
            ImagePath = imagePath;
        }
    }
}