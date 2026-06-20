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
    public class UserRepository : IUserRepository
    {
        private readonly SSDP_Context _context;
        public UserRepository(SSDP_Context context)
        {
            _context = context;
        }
        public async Task<int> AddUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user.UserId;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var users = await _context.Users.FindAsync(id);
            if (users != null)
            {
                _context.Users.Remove(users);
                await _context.SaveChangesAsync();
            }
            return true;
        }


        public async Task<User> GetUser(int UserID)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await _context.Users.Where(x => x.UserId == UserID).FirstOrDefaultAsync();
#pragma warning restore CS8603 // Possible null reference return.
        }

        public async Task<int> GetUser(string name)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await _context.Users.Where(x => x.UserName.ToUpper() == name.ToUpper()).Select(x => x.UserId).FirstOrDefaultAsync();
#pragma warning restore CS8603 // Possible null reference return.
        }

        public async Task<bool> UpdateUser(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;

        }
    }
}
