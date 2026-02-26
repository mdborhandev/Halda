using Halda.Core.Models.Learning;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IFAQRepository : IBaseRepository<FAQ, string>
    {
        public Task<List<FAQ>> GetAllFAQbyCourseID(string cid);
        Task<List<FAQ>> GetFAQsByCourseId(string courseId);



       Task<FAQ> SaveFAQ(FAQ faq);

        Task<List<FAQ>> SetId(string demoid, string courseId);
        Task<bool> DeleteFAQ(string id);

    }

}
