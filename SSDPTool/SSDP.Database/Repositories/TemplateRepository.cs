using Microsoft.EntityFrameworkCore;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Database.Repositories
{
    public class TemplateRepository : ITemplateRepository
    {
        private readonly SSDP_Context _context;
        public TemplateRepository(SSDP_Context context)
        {
            _context = context;
        }
        public async Task DeleteTempateMaster(int masterId)
        {
            var TemplateMaster = await _context.CategoryTemplates.FindAsync(masterId);
            if (TemplateMaster != null)
            {
                TemplateMaster.IsActive = false;
                TemplateMaster.ModifiedDate = DateTime.Now;
                _context.CategoryTemplates.Update(TemplateMaster);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<CategoryTemplate> GetTempateMaster(string TemplateName)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await _context.CategoryTemplates.Where(x => x.TemplateName.ToUpper() == TemplateName.ToUpper()).FirstOrDefaultAsync();
#pragma warning restore CS8603 // Possible null reference return.
        }

        public async Task<int> InsertTempateMaster(CategoryTemplate categoryTemplate)
        {
            _context.CategoryTemplates.Add(categoryTemplate);
            await _context.SaveChangesAsync();
            return categoryTemplate.TemplateId;
        }

        public async Task UpdateTemplateMaster(CategoryTemplate categoryTemplate)
        {
            _context.CategoryTemplates.Update(categoryTemplate);
            await _context.SaveChangesAsync();
        }
    }
}
