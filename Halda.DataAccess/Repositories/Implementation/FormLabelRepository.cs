using Halda.Core.Models.Setting_Configuration;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class FormLabelRepository : BaseRepository<FormLabel, string>, IFormLabelRepository
    {
        public FormLabelRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        // Method to get labels of a form
        public async Task<FormLabel> GetFormLabelsAsync(string formName, string companyId)
        {
            var formLabel = await _dbContext.formLabels
                .Include(f => f.LabelInfo)
                .FirstOrDefaultAsync(f => f.FormName == formName && f.CompanyId == companyId && f.IsDelete == false);

            return formLabel;
        }

        public async Task UpdateFormLabelsAsync(FormLabel formLabel)
        {
            _dbContext.formLabels.Update(formLabel);
        }

        public async Task AddFormLabelsAsync(FormLabel formLabel)
        {
            _dbContext.formLabels.Add(formLabel);
        }

        public async Task DeleteFormLabelsAsync(FormLabel formLabel)
        {
            _dbContext.formLabels.Remove(formLabel);
        }
    }
}
