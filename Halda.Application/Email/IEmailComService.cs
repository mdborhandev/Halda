namespace Halda.Application.Email;
public interface IEmailComService
{
    Task SendEmailFromCompanyAsync(string companyId, List<string> emails, string subject, string htmlMessage);

    Task SendEmailFromCompanyAsync(string companyId, string email, string subject, string htmlMessage);
    Task SendEmailFromCompanyAsync(string companyId, string email, string subject, string htmlMessage, Stream fileStream, string fileName);

}
