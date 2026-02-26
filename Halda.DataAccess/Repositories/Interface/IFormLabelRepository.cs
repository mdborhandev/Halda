using Halda.Core.Models.Setting_Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IFormLabelRepository : IRepository<FormLabel, string>
    {
        Task<FormLabel> GetFormLabelsAsync(string formName, string companyId);
        Task UpdateFormLabelsAsync(FormLabel formLabel);
        Task AddFormLabelsAsync(FormLabel formLabel);
        Task DeleteFormLabelsAsync(FormLabel formLabel);
    }
}
