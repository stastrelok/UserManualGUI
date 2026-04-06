using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BookPortal.Data;
using BookPortal.Models.Entities;
using BookPortal.ViewModels;

namespace BookPortal.Services
{
    public interface IAuthService
    {
        User Authenticate(LoginViewModel model);
        bool Register(RegisterViewModel model);
    }

    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public User Authenticate(LoginViewModel model)
        {
            var hash = HashPassword(model.Password);
            return _context.Users.FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == hash);
        }

        public bool Register(RegisterViewModel model)
        {
            if (_context.Users.Any(u => u.Email == model.Email)) return false;

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = HashPassword(model.Password),
                Role = "User" 
            };

            _context.Users.Add(user);
            _context.SaveChanges();
            return true;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}