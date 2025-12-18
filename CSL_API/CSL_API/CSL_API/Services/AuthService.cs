using CSL_API.Data;
using CSL_API.Data.Entities;
using Microsoft.AspNetCore.Identity.Data;

namespace CSL_API.Services
{
    public class AuthService
    {
        private readonly CSLContext _context;
        private readonly JwtService _jwtService;
        public AuthService(CSLContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public bool register(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(c => c.Username == username);
            if (user == null)
                return false;

            try
            {
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
                var newUser = new User
                {
                    Username = username,
                    Password = passwordHash,
                    Role = "user"
                };

                _context.Add(newUser);
                _context.SaveChanges();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
            return true;
        }

        public string Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(c => c.Username == username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
                return null;

            return _jwtService.GenerateToken(user);

        }
    }
}
