using System;

namespace DVLD_Domain.PeopleDTO
{
    public class PersonListDTO
    {
        public int PersonID { get; set; }

        public string NationalNo { get; set; }

        public string FirstName { get; set; }

        public string SecondName { get; set; }

        public string ThirdName { get; set; }

        public string LastName { get; set; }

        public string Gender { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Nationality { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
    }
}