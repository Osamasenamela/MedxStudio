using MedxStudio.Data;
using MedxStudio.Models;
using MedxStudio.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MedxStudio.Services
{
    public class CustomAuthenticationService : ICustomAuthenticationService
    {
        private readonly HospitalContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public CustomAuthenticationService(HospitalContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<User> AuthenticateUserAsync(string username, string password)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

            if (user != null && await ValidatePasswordAsync(password, user.PasswordHash))
            {
                // Update last login
                user.LastLoginDate = DateTime.Now;
                await _context.SaveChangesAsync();
                return user;
            }

            return null;
        }

        public async Task<bool> ValidatePasswordAsync(string password, string hash)
        {
            var result = _passwordHasher.VerifyHashedPassword(null, hash, password);
            return result == PasswordVerificationResult.Success;
        }

        public async Task<string> HashPasswordAsync(string password)
        {
            return _passwordHasher.HashPassword(null, password);
        }
    }
}
