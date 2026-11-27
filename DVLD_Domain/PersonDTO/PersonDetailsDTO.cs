using System;

namespace DVLD_Domain.PeopleDTO
{
    public class PersonDetailsDTO
    {
        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string CountryName { get; set; }
        public string ImagePath { get; set; }

        public string FullName
        {
            get { return string.Join(" ", new[] { FirstName, SecondName, ThirdName, LastName }).Replace("  ", " "); }
        }
    }
}
