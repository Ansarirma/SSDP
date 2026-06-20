using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;

namespace SSDP.Database.Repositories
{
    public class MenuRepository : IMenuRepository
    {
        private readonly SSDP_Context _context;
        public MenuRepository(SSDP_Context context)
        {
            _context = context;
        }
        public async Task<List<OpsTowerMaster>> GetMenus(string UserName)
        {
            return await (from mainMenu in _context.OpsTowerMasters
                          join subMenu in _context.FeatureCategories on mainMenu.TowerId equals subMenu.TowerId
                          join userAccess in _context.UserAccesses on subMenu.CategoryId equals userAccess.CategoryId
                          join user in _context.Users on userAccess.UserId equals user.UserId
                          where user.UserName.Equals(UserName, StringComparison.OrdinalIgnoreCase) && mainMenu.IsActive == true && subMenu.IsActive == true && userAccess.IsActive == true && user.IsActive == true
                          select mainMenu)
                .ToListAsync();
        }

        public async Task<int> InsertMenuAsync(OpsTowerMaster menu)
        {
            _context.OpsTowerMasters.Add(menu);
            await _context.SaveChangesAsync();
            return menu.TowerId;
        }

        public async Task UpdateMenuAsync(OpsTowerMaster menu)
        {
            _context.OpsTowerMasters.Update(menu);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteMenuAsync(int menuId)
        {
            var menu = await _context.FeatureCategories.FindAsync(menuId);
            if (menu != null)
            {
                menu.IsActive = false;
                _context.FeatureCategories.Update(menu);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsMenuExists(string MenuName,bool isSubmenu = false, int MenuID = 0)
        {
            if (isSubmenu)
            {
                return await _context.FeatureCategories.Where(x => x.CategoryName.ToUpper() == MenuName.ToUpper() && x.TowerId == MenuID).AnyAsync();
            }
            else
            {
                return await _context.OpsTowerMasters.Where(x => x.TowerName.ToUpper() == MenuName.ToUpper()).AnyAsync();
            }
        }

        public async Task<OpsTowerMaster> GetMenuByMenuName(string MenuName)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await _context.OpsTowerMasters.Where(x => x.TowerName.ToUpper() == MenuName.ToUpper()).FirstOrDefaultAsync();
#pragma warning restore CS8603 // Possible null reference return.
        }

        public Task<List<OpsTowerMaster>> GetAllMenu()
        {
            return _context.OpsTowerMasters.Where(x => x.IsActive == true).ToListAsync();
        }
        public Task<List<FeatureCategory>> GetSubMenu()
        {
            return _context.FeatureCategories.Where(x => x.IsActive == true).ToListAsync();
        }

        public async Task<int> InsertCategory(FeatureCategory category)
        {
            _context.FeatureCategories.Add(category);
            await _context.SaveChangesAsync();
            return category.CategoryId;
        }

        public async Task UpdateFeatureCatergory(FeatureCategory category)
        {
            _context.FeatureCategories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFeatureCategory(int FeatureID)
        {
            var category = await _context.FeatureCategories.FindAsync(FeatureID);
            if (category != null)
            {
                category.IsActive = false;
                _context.FeatureCategories.Update(category);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<FeatureCategory> GetSubMenuByMenuName(string FeatureName, int MenuID)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await _context.FeatureCategories.Where(x => x.CategoryName.ToUpper() == FeatureName.ToUpper() && x.TowerId == MenuID).FirstOrDefaultAsync();
#pragma warning restore CS8603 // Possible null reference return.
        }
    }
}
