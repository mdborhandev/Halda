using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Models.Administration;
using Halda.Core.Models;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IAssignmentRepository : IRepository<Assignment, string>
    {
        Task SaveMarks(AssignmentStatusDTO assignmentStatusDTOs, CancellationToken token);
    }

    public interface IDocTypeRepository : IRepository2nd<DocTypeModel, string>
    {

    }

    public interface IDocumentPrefixRepository : IRepository<DocPrefixModel, string>
    {
        IQueryable<DocPrefixModel> GetAll();
        Task<DocPrefixDTO?> GetDocPrefixForEntityAsync(string docType, string companyId, CancellationToken token);
    }

    public interface IColumnFilterRepository : IRepository<ColumnFilterModel, string>
    {

    }

    

}
