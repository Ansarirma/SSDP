using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;

namespace SSDP.Database.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly SSDP_Context _context;

        public TokenRepository(SSDP_Context context)
        {
            _context = context;
        }
        public async Task<int> AddUserToken(Token token)
        {
            _context.Tokens.Add(token);
            await _context.SaveChangesAsync();
            return token.TokenId;
        }

        public async Task<bool> DeleteToken(List<Token> tokens)
        {
            _context.Tokens.RemoveRange(tokens);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserToken(int TokenID)
        {
            var token = await _context.Tokens.FindAsync(TokenID);
            if (token != null)
            {
                token.IsActive = false;
                await _context.SaveChangesAsync();
            }
            return true;
        }

        public async Task<List<Token>> GetAllEpiredToken()
        {
            var tokens = await _context.Tokens.Where(x => x.IsActive == false || x.ExpiryTime < DateTime.Now).ToListAsync();
            return tokens;
        }

        public async Task<Token> GetUserToken(int UserID)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await _context.Tokens.Where(x => x.UserId == UserID && x.IsActive == true).FirstOrDefaultAsync();
#pragma warning restore CS8603 // Possible null reference return.
        }
    }
}
