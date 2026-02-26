using Halda.Core.Models.Learning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IExpertReviewRepository : IBaseRepository<ExpertReview, string>
    {
       Task<List<object>> GetReviewsWithEmployeeDetailsByCourseIdAsync(string cid);
    }
}