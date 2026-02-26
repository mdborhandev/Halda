using Halda.Core.Models.Learning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IAssessmentRepository: IBaseRepository<Assessment, string>
    {
        Task<IEnumerable<Assessment>> GetFinalAssessmentsByCourseIdAsync(string courseId);
        Task<IEnumerable<Assessment>> GetQuizByMaterialIdAsync(string materialId);
        Task<bool> UpdateTimeByCourseIdAsync(string courseId, int newTime);
        Task<bool> DeleteAssessmentByMaterialIdAsync(string cid);
        Task<bool> DeleteAssessmentByCourseIdAsync(string cid);
    }
}
