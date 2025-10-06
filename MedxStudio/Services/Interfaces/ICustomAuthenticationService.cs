using MedxStudio.Models;
using Microsoft.Identity.Client;

namespace MedxStudio.Services.Interfaces
{
    public interface ICustomAuthenticationService
    {
        Task<User> AuthenticateUserAsync(string username, string password);
        Task<bool> ValidatePasswordAsync(string password, string hash);
        Task<string> HashPasswordAsync(string password);
    }
}
