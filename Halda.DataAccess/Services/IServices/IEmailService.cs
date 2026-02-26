using Halda.Core.DTO;

namespace Halda.DataAccess.Services.IServices
{
    public interface IEmailService
    {
        Task SendEmailAsync(MailRequest mailRequest);
        Task ProjectInvitation(ProjectInviteMail mailRequest);
        Task AssignSendEmailAsync(MailRequest mailRequest);
    }
}
