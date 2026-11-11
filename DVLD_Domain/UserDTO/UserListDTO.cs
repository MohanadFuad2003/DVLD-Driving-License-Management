namespace DVLD_Domain.UserDTO
{
    public class UserListDTO
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
    }
}
