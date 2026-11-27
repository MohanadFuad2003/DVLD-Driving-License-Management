namespace DVLD_Domain.UserDTO
{
    // The password is changed from its own screen.
    // ActionByUserID is the logged in user: nobody can freeze his own account.
    public class UpdateUserDTO
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
        public int ActionByUserID { get; set; }
    }
}