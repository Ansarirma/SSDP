using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSDP.Database.Models;

namespace SSDP.Database.Interfaces
{
    public interface ITokenRepository
    {
        Task<int> AddUserToken(Token token);
        Task<bool> DeleteUserToken(int TokenID);
        Task<Token> GetUserToken(int UserID);
        Task<List<Token>> GetAllEpiredToken();
        Task<bool> DeleteToken(List<Token> tokens);
    }
}
