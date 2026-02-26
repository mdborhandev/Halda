using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;


namespace Halda.DataAccess.Repositories.Interface
{
    public interface IProductionTemplatesRepository : IRepository<ProductionTemplate, string>
    {
        Task AddOrUpdateRangeAsync(List<ProductionTemplateDto> models, string companyId, string userId, CancellationToken token);
        Task<List<DesignationProductionTemplateViewModel>> GetProductionTemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size);
        Task<int> GetTotalProductionRecordCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<bool> DeleteByDesignationIdAsync(string designationId, string companyId);

        Task<List<ProductionTemplateViewModel>> GetProductionTemplatesAsync(string designationId, CancellationToken token);
    }
}
