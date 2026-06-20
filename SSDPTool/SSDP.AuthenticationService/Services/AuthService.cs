using Microsoft.IdentityModel.Tokens;
using System.DirectoryServices.AccountManagement;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using SSDP.AuthenticationService.Interfaces;
using SSDP.Common.Helpers;
using SSDP.Common.Models;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;

namespace SSDP.AuthenticationService.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IUserRepository _userRespository;
        private readonly ITokenRepository _tokenRespository;
        private readonly IUserAuditRepository _userAuditRepository;
        public AuthService(IConfiguration configuration, IRoleRepository roleRepository, IUserRoleRepository userRoleRepository, IUserRepository userRespository, ITokenRepository tokenRespository, IUserAuditRepository userAuditRepository)
        {
            _configuration = configuration;
            _roleRepository = roleRepository;
            _userRoleRepository = userRoleRepository;
            _userRespository = userRespository;
            _tokenRespository = tokenRespository;
            _userAuditRepository = userAuditRepository;
        }

        public async Task<ResponseLoginModel?> AuthenticateAsync(LoginModel loginModel)
        {
            bool isValid = false;
            if (await _userRespository.GetUser(loginModel.Username) > 0)
            {
                try
                {
                    // Active Directory Validation
                    var domain = _configuration["ADSettings:Domain"] ?? "HMSA";
                    using (var context = new PrincipalContext(ContextType.Domain, domain))
                    {
                        isValid = await Task.Run(() => context.ValidateCredentials(loginModel.Username.ToUpper(), loginModel.Password));
                    }
                }
                catch (Exception)
                {
                    isValid = false;
                }
                if (isValid)
                {
                    ResponseLoginModel userModel = await GetUser(loginModel.Username);
                    Token? token = await _tokenRespository.GetUserToken(await _userRespository.GetUser(loginModel.Username));
                    if (token != null)
                    {
                        bool isTokenExpired = token.ExpiryTime < DateTime.Now ? true : false;
                        if (!isTokenExpired)
                        {
                            await _tokenRespository.DeleteUserToken(token.TokenId!);
                        }
                        token = new Token();
                        token = await GenerateJwtToken(userModel, false, string.Empty);
                        token!.SystemIp = loginModel.SystemIp;
                        token!.Browser = loginModel.Browser;
                        token!.IsActive = true;
                        token!.TokenId = await _tokenRespository.AddUserToken(token);
                        userModel.AccessToken.Token = token.UserToken;
                        userModel.AccessToken.ExpiryTime = token.ExpiryTime!.Value;
                    }
                    else
                    {
                        token = new Token();
                        token = await GenerateJwtToken(userModel, false, string.Empty);
                        if (token != null)
                        {
                            token!.SystemIp = loginModel.SystemIp;
                            token!.Browser = loginModel.Browser;
                            token!.IsActive = true;
                            userModel.AccessToken.Token = token.UserToken;
                            userModel.AccessToken.ExpiryTime = token.ExpiryTime!.Value;
                            token.TokenId = await _tokenRespository.AddUserToken(token);
                        }
                        userModel.AccessToken.Token = token!.UserToken;
                        userModel.AccessToken.ExpiryTime = token.ExpiryTime!.Value;
                    }
                    var roles = await _roleRepository.GetRolebyUsers(userModel.ID);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                    UserLoginAudit userLoginAudit = new UserLoginAudit()
                    {
                        UserId =  await _userRespository.GetUser(userModel.ID),
                        LoginInTime = DateTime.Now,
                        CreatedBy = userModel.ID,
                        CreatedDate = DateTime.Now,
                        Browser = loginModel.Browser,
                        SystemIp = loginModel.SystemIp,
                        RoleName = roles!.FirstOrDefault().RoleName
                    };
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                    await _userAuditRepository.AddUserAudit(userLoginAudit);
                    return userModel;

                }
            }
            return null;
        }

        public async Task<ResponseLoginModel> GetUser(string username)
        {
            var domain = _configuration["ADSettings:Domain"] ?? "HMSA";
            UserPrincipal? principalContext = null;
            using (var context = new PrincipalContext(ContextType.Domain, domain))
            {
                principalContext = await Task.Run(() => UserPrincipal.FindByIdentity(context, username.ToUpper()));
            }
            return new ResponseLoginModel
            {
                EmailAddress = principalContext.EmailAddress,
                FristName = principalContext.GivenName,
                ID = principalContext.EmployeeId,
                LastName = principalContext.Surname
            };


        }

        private async Task<Token?> GenerateJwtToken(ResponseLoginModel userModel, bool IsRenewal, string RenewalKey)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secret = jwtSettings.GetValue<string>("Secret") ?? "DefaultSuperSecretKey1234567890123456";
            var key = IsRenewal ? Encoding.ASCII.GetBytes(RenewalKey) : Encoding.ASCII.GetBytes(secret);
            var roles = await _roleRepository.GetRolebyUsers(userModel.ID);
            if (roles.Any())
            {
                DateTime ExpiryTime = DateTime.Now.AddHours(jwtSettings.GetValue<int>("ExpirationHours", 8));
                var tokenHandler = new JwtSecurityTokenHandler();
                var Claims = new Claim[]
                {
                new Claim(ClaimTypes.Name,userModel.FristName +string.Empty + userModel.LastName),
                new Claim("UserID",userModel.ID),
                new Claim(ClaimTypes.Email, userModel.EmailAddress),
                };
                roles.ToList().ForEach(x => Claims = Claims.Append(new Claim(ClaimTypes.Role, x.RoleName)).ToArray());
                var tokenDescriptor = new JwtSecurityToken(
                     issuer: jwtSettings.GetValue<string>("Issuer"),
                     audience: jwtSettings.GetValue<string>("Audience"),
                     claims: Claims,
                     expires: ExpiryTime,
                     signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                    );

                var token = tokenHandler.WriteToken(tokenDescriptor);
                return new Token()
                {
                    UserId = await _userRespository.GetUser(userModel.ID),
                    UserToken = token,
                    RenewalTokenKey = GenerateRefreshToken(),
                    CreatedBy = userModel.ID,
                    ExpiryTime = ExpiryTime,

                };
            }
            return null;
        }
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var ng = RandomNumberGenerator.Create())
            {
                ng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        public async Task<ResponseLoginModel?> RenewToken(ResponseLoginModel userModel)
        {
            int UserID = await _userRespository.GetUser(userModel.ID);
            Token OldToken = await _tokenRespository.GetUserToken(UserID);
            Token? token = await GenerateJwtToken(userModel, true, OldToken.RenewalTokenKey);
            if (token != null)
            {
                token!.TokenId = await _tokenRespository.AddUserToken(token);
                userModel.AccessToken.Token = token!.UserToken;
                userModel.AccessToken.ExpiryTime = token.ExpiryTime!.Value;
            }
            return userModel;
        }


        public async Task<bool> Logout(ResponseLoginModel userModel)
        {
            int UserID = await _userRespository.GetUser(userModel.ID);
            var userLoginAudit = await _userAuditRepository.GetLatestAudit(UserID);
            Token token = await _tokenRespository.GetUserToken(UserID);
            bool IsLoggedOut = await _tokenRespository.DeleteUserToken(token.TokenId);
            if (IsLoggedOut)
            {
                if (userLoginAudit != null)
                {
                    userLoginAudit.ModifiedBy = userModel.ID;
                    userLoginAudit.ModifiedDate = DateTime.Now;
                    userLoginAudit.LogoutTime = DateTime.Now;

                    await _userAuditRepository.UpdateUserAudit(userLoginAudit);
                }
            }
            return true;
        }
    }
}
