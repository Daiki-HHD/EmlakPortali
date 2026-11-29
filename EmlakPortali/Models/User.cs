namespace EmlakPortali.Models
{
    public class User : BaseEntity
    {
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }   // PBKDF2 hash (düz parola tutulmaz)
        public string Role { get; set; }       // Admin / Uye
        public string PhotoUrl { get; set; }
    }
}
