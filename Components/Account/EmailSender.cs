

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using BlazorWithIdentity.Data;
using System.Net.Mail;
using System.Net;



namespace BlazorWithIdentity.Components.Account;
public class EmailSender : IEmailSender<ApplicationUser>
{
    private readonly IConfiguration _configuration;

    public EmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendConfirmationLinkAsync(
        ApplicationUser user,
        string email,
        string confirmationLink)
    {
        await SendEmailAsync(
            email,
            "Hesabınızı Onaylayın",
            $"Hesabınızı onaylamak için <a href='{confirmationLink}'>buraya tıklayın.</a>");
    }

    public async Task SendPasswordResetLinkAsync(
        ApplicationUser user,
        string email,
        string resetLink)
    {
        await SendEmailAsync(
            email,
            "Şifre Sıfırlama",
            $"Şifrenizi sıfırlamak için <a href='{resetLink}'>buraya tıklayın.</a>");
    }

    public async Task SendPasswordResetCodeAsync(
        ApplicationUser user,
        string email,
        string resetCode)
    {
        await SendEmailAsync(
            email,
            "Şifre Sıfırlama Kodu",
            $"Şifre sıfırlama kodunuz: <strong>{resetCode}</strong>");
    }

    private async Task SendEmailAsync(
        string to,
        string subject,
        string body)
    {
        var settings = _configuration
            .GetSection("EmailSettings");

        using var client = new SmtpClient(
            settings["SmtpServer"],
            int.Parse(settings["Port"]!));

        client.EnableSsl = true;

        client.Credentials = new NetworkCredential(
            settings["Username"],
            settings["Password"]);

        using var message = new MailMessage
        {
            From = new MailAddress(
                settings["Username"]!,
                "Zenesku"),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        message.To.Add(to);

        await client.SendMailAsync(message);
    }
}