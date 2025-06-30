namespace APIStarterX.Models
{
    public class LoginRequestModel
    {
        public LoginRequestModel(string username, string password) 
        {
            UserName = username;
            Password = password;
        }
        public override bool Equals(object obj)
        {
            return obj is LoginRequestModel other &&
                   UserName == other.UserName &&
                   Password == other.Password;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(UserName, Password);
        }
        public string? UserName { get; set; }
        public string? Password { get; set; }

    }
}
