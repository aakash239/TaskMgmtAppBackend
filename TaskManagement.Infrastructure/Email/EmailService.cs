using Microsoft.Extensions.Options;
using Taskmanagement.Application.Interfaces;
using TaskManagement.Core.Configuration;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MailKit;

namespace TaskManagement.Application.Services;

public class EmailService(IOptions<EmailSettings> emailOptions) : IEmailService
{
    private readonly EmailSettings _settings = emailOptions.Value;
    public async Task SendEmailAsync(string recipient, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        if(string.IsNullOrWhiteSpace(_settings.Username) ||
            string.IsNullOrWhiteSpace(_settings.AppPassword) ||
            string.IsNullOrWhiteSpace(_settings.FromEmail))
        {
            throw new InvalidOperationException("Email SMTP settings are not configured properly.");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
                                _settings.FromName,
                                _settings.FromEmail
                            ));
        message.To.Add(MailboxAddress.Parse(recipient));
        message.Subject = subject;
        message.Body = new BodyBuilder{
                            HtmlBody = htmlBody
                        }.ToMessageBody();

        //Using Smtp client to send emails
        using var smtpClient = new SmtpClient();

        await smtpClient.ConnectAsync(
                            _settings.Host,
                            _settings.Port,
                            SecureSocketOptions.StartTls,
                            cancellationToken
        );

        try
        {
            await smtpClient.AuthenticateAsync(_settings.Username, _settings.AppPassword, cancellationToken);
            await smtpClient.SendAsync(message, cancellationToken);
        }
        finally
        {
            if (smtpClient.IsConnected)
            {
                await smtpClient.DisconnectAsync(true, cancellationToken);
            }
        }
    }
}