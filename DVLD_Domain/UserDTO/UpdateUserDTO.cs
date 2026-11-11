
namespace DVLD_Domain.UserDTO
{
    public class UpdateUserDTO : UserDTO
    {
        public int UserID { get; set; }

        public UpdateUserDTO(int userID, int personID,string userName, string password, bool isActive)
            : base(personID, userName, password, isActive)  {
            UserID = userID;
        }
    }
}
