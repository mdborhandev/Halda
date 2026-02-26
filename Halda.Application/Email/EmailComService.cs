using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.Email;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Halda.Application.Email;

public class EmailComService : IEmailComService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly SMTPConfigModel _smtpConfig;
    public EmailComService(IUnitOfWork unitOfWork, IOptions<SMTPConfigModel> smtpConfigOptions)
    {
        _unitOfWork = unitOfWork;
        _smtpConfig = smtpConfigOptions.Value;
    }


    public async Task SendEmailFromCompanyAsync(string companyId, string email, string subject, string htmlMessage)
    {
        if (string.IsNullOrEmpty(companyId))
            throw new ArgumentNullException(nameof(companyId));
        if (string.IsNullOrEmpty(email))
            throw new ArgumentNullException(nameof(email));

        var emailConfig = await _unitOfWork.emailConfigRepository.GetEmailConfigAsync(companyId, CancellationToken.None);
        if (emailConfig == null)
        {
            // company-specific email config not found, use default SMTP config
            emailConfig = new EmailConfig()
            {
                EnableSSL = _smtpConfig.EnableSSL,
                Host = _smtpConfig.Host,
                IsBodyHTML = _smtpConfig.IsBodyHTML,
                Password = _smtpConfig.Password,
                Port = _smtpConfig.Port,
                SenderAddress = _smtpConfig.SenderAddress,
                SenderDisplayName = _smtpConfig.SenderDisplayName,
                UseDefaultCredentials = _smtpConfig.UseDefaultCredentials,
                UserName = _smtpConfig.UserName

            };
        }

        //// Configure TLS/SSL settings
        //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

        //// Custom certificate validation handler with detailed logging
        //ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) =>
        //{
        //    if (sslPolicyErrors == SslPolicyErrors.None)
        //        return true;

        //    return true;


        //};

        try
        {
            using (var mailMessage = new MailMessage())
            {
                mailMessage.Subject = subject;
                mailMessage.Body = htmlMessage;
                mailMessage.From = new MailAddress(emailConfig.SenderAddress, emailConfig.SenderDisplayName);
                mailMessage.IsBodyHtml = emailConfig.IsBodyHTML;
                mailMessage.To.Add(email);
                mailMessage.BodyEncoding = Encoding.UTF8;

                using (var smtpClient = new SmtpClient())
                {
                    smtpClient.Host = emailConfig.Host;
                    smtpClient.Port = emailConfig.Port;
                    smtpClient.EnableSsl = emailConfig.EnableSSL;
                    smtpClient.UseDefaultCredentials = emailConfig.UseDefaultCredentials;

                    if (!emailConfig.UseDefaultCredentials)
                    {
                        smtpClient.Credentials = new NetworkCredential(emailConfig.UserName, emailConfig.Password);
                    }

                    smtpClient.Timeout = 30000; // 30 seconds

                    try
                    {
                        await smtpClient.SendMailAsync(mailMessage);

                    }
                    catch (SmtpException)
                    {
                        throw;
                    }
                }
            }
        }
        catch (Exception)
        {
            throw ;
        }
    }


    public async Task SendEmailFromCompanyAsync(string companyId, List<string> emails, string subject, string htmlMessage)
    {
        var emailConfig = await _unitOfWork.emailConfigRepository.GetEmailConfigAsync(companyId, CancellationToken.None);

        if (emailConfig == null)
        {
            // company-specific email config not found, use default SMTP config
            emailConfig = new EmailConfig()
            {
                EnableSSL = _smtpConfig.EnableSSL,
                Host = _smtpConfig.Host,
                IsBodyHTML = _smtpConfig.IsBodyHTML,
                Password = _smtpConfig.Password,
                Port = _smtpConfig.Port,
                SenderAddress = _smtpConfig.SenderAddress,
                SenderDisplayName = _smtpConfig.SenderDisplayName,
                UseDefaultCredentials = _smtpConfig.UseDefaultCredentials,
                UserName = _smtpConfig.UserName

            };
        }

        MailMessage mailMessage = new MailMessage
        {
            Subject = subject,
            Body = htmlMessage,
            From = new MailAddress(emailConfig.SenderAddress, emailConfig.SenderDisplayName),
            IsBodyHtml = emailConfig.IsBodyHTML
        };

        foreach (var toEmail in emails)
        {
            mailMessage.To.Add(toEmail);
        }

        NetworkCredential networkCredential = new NetworkCredential(emailConfig.UserName, emailConfig.Password);

        SmtpClient smtpClient = new SmtpClient
        {
            Host = emailConfig.Host,
            Port = emailConfig.Port,
            EnableSsl = emailConfig.EnableSSL,
            UseDefaultCredentials = emailConfig.UseDefaultCredentials,
            Credentials = networkCredential
        };

        mailMessage.BodyEncoding = Encoding.Default;

        await smtpClient.SendMailAsync(mailMessage);
    }

    public async Task SendEmailFromCompanyAsync(string companyId, string email, string subject, string htmlMessage, Stream fileStream, string fileName)
    {
        var emailConfig = await _unitOfWork.emailConfigRepository.GetEmailConfigAsync(companyId, CancellationToken.None);

        if (emailConfig == null)
        {
            // company-specific email config not found, use default SMTP config
            emailConfig = new EmailConfig()
            {
                EnableSSL = _smtpConfig.EnableSSL,
                Host = _smtpConfig.Host,
                IsBodyHTML = _smtpConfig.IsBodyHTML,
                Password = _smtpConfig.Password,
                Port = _smtpConfig.Port,
                SenderAddress = _smtpConfig.SenderAddress,
                SenderDisplayName = _smtpConfig.SenderDisplayName,
                UseDefaultCredentials = _smtpConfig.UseDefaultCredentials,
                UserName = _smtpConfig.UserName

            };
        }

        MailMessage mailMessage = new MailMessage
        {
            Subject = subject,
            Body = htmlMessage,
            From = new MailAddress(emailConfig.SenderAddress, emailConfig.SenderDisplayName),
            IsBodyHtml = emailConfig.IsBodyHTML,
        };
        mailMessage.To.Add(email);

        if (fileStream != null && fileStream.Length > 0)
        {
            var attachment = new Attachment(fileStream, fileName);
            mailMessage.Attachments.Add(attachment);
        }

        NetworkCredential networkCredential = new NetworkCredential(emailConfig.UserName, emailConfig.Password);

        using SmtpClient smtpClient = new SmtpClient
        {
            Host = emailConfig.Host,
            Port = emailConfig.Port,
            EnableSsl = emailConfig.EnableSSL,
            UseDefaultCredentials = emailConfig.UseDefaultCredentials,
            Credentials = networkCredential,
        };

        mailMessage.BodyEncoding = Encoding.Default;

        await smtpClient.SendMailAsync(mailMessage);
    }


}