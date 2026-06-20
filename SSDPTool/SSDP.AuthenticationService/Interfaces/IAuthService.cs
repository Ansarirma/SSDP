using System.DirectoryServices.AccountManagement;
using SSDP.Common.Models;
using SSDP.Database.Models;

namespace SSDP.AuthenticationService.Interfaces;

public interface IAuthService
{
    Task<ResponseLoginModel?> AuthenticateAsync(LoginModel loginModel);
    Task<ResponseLoginModel?> RenewToken(ResponseLoginModel userModel);
    Task<bool> Logout(ResponseLoginModel userModel);
    Task<ResponseLoginModel> GetUser(string username);
}
