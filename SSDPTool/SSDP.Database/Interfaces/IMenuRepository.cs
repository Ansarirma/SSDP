using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSDP.Database.Models;

namespace SSDP.Database.Interfaces
{
    public interface IMenuRepository
    {
        Task<List<OpsTowerMaster>> GetMenus(string UserName);
        Task<int> InsertMenuAsync(OpsTowerMaster menu);
        Task UpdateMenuAsync(OpsTowerMaster menu);
        Task DeleteMenuAsync(int menuId);
        Task<bool> IsMenuExists(string MenuName, bool isSubmenu = false, int MenuID = 0);
        Task<OpsTowerMaster> GetMenuByMenuName(string MenuName);
        Task<List<OpsTowerMaster>> GetAllMenu();
        Task<List<FeatureCategory>> GetSubMenu();
        Task<int> InsertCategory(FeatureCategory category);
        Task UpdateFeatureCatergory(FeatureCategory category);
        Task DeleteFeatureCategory(int FeatureID);
        Task<FeatureCategory> GetSubMenuByMenuName(string FeatureName, int MenuID);
    }
}
