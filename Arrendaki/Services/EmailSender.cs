
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using MailKit;

namespace Arrendaki.Services;

public class EmailSender(IConfiguration config) : IEmailSender
{
    public async Task SendEmailAsync(
        string email,
        string subject,
        string htmlMessage)
    {
        var utilizador = config["Email:Utilizador"]
            ?? throw new InvalidOperationException(
                "Falta configurar Email:Utilizador.");

        var senha = config["Email:Senha"]
            ?? throw new InvalidOperationException(
                "Falta configurar Email:Senha.");

        var mensagem = new MimeMessage();

        mensagem.From.Add(
            new MailboxAddress("Arrendaki", utilizador));

        mensagem.To.Add(MailboxAddress.Parse(email));

        mensagem.Subject = subject;

        mensagem.Body = new TextPart("html")
        {
            Text = $"""
                <!doctype html>
                <html lang="pt-PT">
                <head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"></head>
                <body style="margin:0;padding:24px;background:#F5F6F8;color:#1C2128;font-family:Arial,sans-serif;line-height:1.6">
                  <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="max-width:600px;margin:0 auto;background:#fff;border:1px solid #E4E8EF;border-radius:8px">
                    <tr><td style="padding:20px 24px;background:#14315C;color:#fff;font-size:22px;font-weight:700">Arrendaki<span style="color:#F2B632">.</span></td></tr>
                    <tr><td style="padding:28px 24px">{htmlMessage}</td></tr>
                    <tr><td style="padding:16px 24px;border-top:1px solid #E4E8EF;color:#687386;font-size:13px">Mensagem automática do Arrendaki. Não responda diretamente a este e-mail.</td></tr>
                  </table>
                </body>
                </html>
                """
        };

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            "smtp.gmail.com",
            587,
            SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(utilizador, senha);

        await smtp.SendAsync(
            new SmtpSendRequest(mensagem));

        await smtp.DisconnectAsync(true);
    }
}
