using SSDP.Database.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Database.Interfaces
{
    public interface ITemplateRepository
    {
        Task<int> InsertTempateMaster(CategoryTemplate categoryTemplate);
        Task UpdateTemplateMaster(CategoryTemplate categoryTemplate);
        Task DeleteTempateMaster (int masterId);
        Task<CategoryTemplate> GetTempateMaster(string TemplateName);
    }
}
