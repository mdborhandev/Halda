using Halda.Core.Models.Offboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IUserHandoverTemplateRepository : IBaseRepository<UserHandoverTemplate, string>
    {
        //Task<UserHandoverTemplate> CreateUserHandoverTemplateAsync(HandoverTemplateDTO templateDto, string employeeId, string companyid);
    }
}
