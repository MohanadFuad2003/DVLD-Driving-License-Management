using System;

namespace DVLD_Domain.PeopleDTO
{
    public class UpdatePersonDTO : PersonDTO
    {
        public int PersonID { get; set; }

        public UpdatePersonDTO(){}

        public UpdatePersonDTO(int personID,string nationalNo,
            string firstName,string secondName,string thirdName,string lastName,DateTime dateOfBirth,byte gendor,
            string address,string phone,string email,int nationalityCountryID,string imagePath)
        {
            PersonID = personID;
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