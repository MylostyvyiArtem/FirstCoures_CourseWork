
using System.Linq; 
using System.Security.Cryptography; 
using System.Text; 
using Microsoft.EntityFrameworkCore; 
using ComputerSimulator_Library.Models; 

namespace ComputerSimulator_Library.Services
{
    public class UserService 
    {
        private readonly ApplicationDbContext _context; 
        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
        public bool RegisterUser(string username, string password, string role = "user")
        {
            if (_context.Users.Any(u => u.Username == username))
            {
                return false; 
            }

            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password), 
                Role = role
            };

            _context.Users.Add(user); 
            _context.SaveChanges(); 
            return true;
        }
        public User AuthenticateUser(string username, string password)
        {
            var hashedPassword = HashPassword(password); 
            return _context.Users.SingleOrDefault(u => u.Username == username && u.PasswordHash == hashedPassword);
        }
    }
}