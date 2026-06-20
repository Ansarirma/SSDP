using DocumentFormat.OpenXml.Office2021.Excel.RichDataWebImage;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSDP.Common.Models;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;
using System;

namespace SSDP.AdminService.Controllers
{
    [Authorize(Roles = "Super User")]
    [ApiController]
    [Route("[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly ILogger<AdminController> _logger;
        private readonly IMenuRepository _menuRespository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRepository _userRespository;
        public AdminController(ILogger<AdminController> logger, IMenuRepository menuRespository, IRoleRepository roleRepository, IUserRepository userRespository)
        {
            _logger = logger;
            _menuRespository = menuRespository;
            _roleRepository = roleRepository;
            _userRespository = userRespository;
        }

        [HttpGet("Getmenu")]
        public async Task<ActionResult> GetMenu()
        {
            var UserID = User.FindFirst("UserID")!.Value;
            var menus = await _menuRespository.GetMenus(UserID);
            List<MenuModels> menuModels = new List<MenuModels>();
            menuModels = menus
                          .Where(x => x.IsActive == true)
                          .Select(y => new MenuModels
                          {
                              Id = y.TowerId,
                              MenuName = y.TowerName,
                              SubMenuModels = (List<SubMenuModels>)y.FeatureCategories
                              .Where(x => x.IsActive == true && x.TowerId == y.TowerId)
                               .Select(s => new SubMenuModels
                               {
                                   Id = s.CategoryId,
                                   MenuName = s.CategoryName
                               })
                          }).ToList();
            return Ok(menuModels);
        }

        [HttpGet("GetAllMenus")]
        public async Task<ActionResult> GetAllMenu()
        {
            List<OpsMasterModel> opsTowerMasters = new List<OpsMasterModel>();
            var menus = await _menuRespository.GetAllMenu();
            if (menus.Any())
            {
                opsTowerMasters = menus.Select(x => new OpsMasterModel
                {
                    Name = x.TowerName,
                    IsActive = x.IsActive
                }).ToList();
            }
            return Ok(menus);
        }
        [HttpPost("AddOrUpdateOpsMaster")]
        public async Task<ActionResult> AddOrUpdateMenu(OpsMasterModel model)
        {
            if (ModelState.IsValid)
            {
                var UserID = User.FindFirst("UserID")!.Value;
                if (!await _menuRespository.IsMenuExists(model.Name))
                {
                    OpsTowerMaster opsTowerMaster = new OpsTowerMaster();
                    opsTowerMaster.TowerName = model.Name;
                    opsTowerMaster.IsActive = model.IsActive;
                    opsTowerMaster.CreatedBy = UserID;
                    opsTowerMaster.CreatedDate = DateTime.Now;
                    await _menuRespository.InsertMenuAsync(opsTowerMaster);
                }
                else
                {
                    OpsTowerMaster opsTowerMaster = await _menuRespository.GetMenuByMenuName(model.Name);
                    opsTowerMaster.TowerName = model.Name;
                    opsTowerMaster.IsActive = model.IsActive;
                    opsTowerMaster.ModifiedBy = UserID;
                    opsTowerMaster.ModifiedDate = DateTime.Now;
                }
            }
            return Ok();
        }

        [HttpGet("GetAllSubMenu")]
        public async Task<ActionResult> GetAllSubMenu()
        {
            var subMenu = await _menuRespository.GetSubMenu();
            return Ok(subMenu);
        }

        [HttpPost("AddOrUpdateCategory")]
        public async Task<ActionResult> AddOrUpdateMenu(CatergoryFeatureModel model)
        {
            if (ModelState.IsValid)
            {
                var UserID = User.FindFirst("UserID")!.Value;
                if (!await _menuRespository.IsMenuExists(model.Name, true, model.TowerId))
                {
                    FeatureCategory featureCategory = new FeatureCategory();
                    featureCategory.CategoryName = model.Name;
                    featureCategory.IsActive = model.IsActive;
                    featureCategory.CreatedBy = UserID;
                    featureCategory.CreatedDate= DateTime.Now;
                    featureCategory.TowerId = model.TowerId;
                    featureCategory.CategoryId = await _menuRespository.InsertCategory(featureCategory);
                }
                else
                {
                    FeatureCategory featureCategory = await _menuRespository.GetSubMenuByMenuName(model.Name,model.TowerId);
                    featureCategory.IsActive = model.IsActive;
                    featureCategory.ModifiedBy = UserID;
                    featureCategory.ModifiedDate = DateTime.Now;
                    featureCategory.CategoryName= model.Name;
                    featureCategory.TowerId= model.TowerId;
                    await _menuRespository.UpdateFeatureCatergory(featureCategory);
                }
            }
            return Ok();
        }

        [HttpGet("GetAllRoles")]
        public async Task<ActionResult> GetAllRoles()
        {
            List<RoleModel> roleModel = new List<RoleModel>();
            var roles = await _roleRepository.GetAllRolesAsync();
            roleModel = roles.Select(x => new RoleModel { RoleID = x.RoleId, RoleName = x.RoleName }).ToList();
            return Ok(roleModel);
        }
        [HttpPost("AddUser")]
        public async Task<ActionResult> AddUser(UserModel userModel)
        {
            if (ModelState.IsValid)
            {
                var UserID = User.FindFirst("UserID")!.Value;
                SSDP.Database.Models.User user = new User();
                user.UserName = userModel.UserName;
                user.IsActive = userModel.IsActive;
                user.CreatedBy = UserID;
                user.CreatedDate = DateTime.Now;
                await _userRespository.AddUser(user);
            }
            return Ok();
        }
    }
}
