using Application.Interfaces.IServices.IAuthServices;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCase.AuthServices
{
    public class EmailService : IEmailService
    {

        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _senderEmail;
        private readonly string _senderPassword;        

        public EmailService(IConfiguration configuration)
        {
            _smtpServer = "smtp.gmail.com";
            _smtpPort = 587;
            _senderEmail = "rentify2025@gmail.com";            
            _senderPassword = configuration["EmailSettings:SenderPassword"];

            if (string.IsNullOrEmpty(_senderPassword))
            {
                throw new Exception("Falta 'EmailSettings:SenderPassword' en User Secrets o config.");
            }
        }

        public async Task SendPasswordResetEmail(string email, string resetCode)
        {

            string subject = "Rentify | Código de restablecimiento de contraseña";
            string body = $"Se ha solicitado el restablecimiento de su contraseña. En caso de no haber sido usted, desestime este mail. \n \n Su código para restablecer la contraseña es: {resetCode}";

            using (var smtpClient = new SmtpClient(_smtpServer, _smtpPort))
            {
                smtpClient.Credentials = new NetworkCredential(_senderEmail, _senderPassword);
                smtpClient.EnableSsl = true;

                var mailMessage = new MailMessage(_senderEmail, email, subject, body);

                try
                {
                    await smtpClient.SendMailAsync(mailMessage);
                }
                catch (SmtpException ex)
                {

                    throw new Exception("Error al enviar el correo electrónico", ex);
                }
            }
        }

        public async Task SendEmailVerification(string email, string verificationCode)
        {
            string subject = "Rentify | Verificación";
            string body = $"Bienvenido, para activar tu cuenta, ingresa el siguiente código de verificación: {verificationCode}";

            using (var smtpClient = new SmtpClient(_smtpServer, _smtpPort))
            {
                smtpClient.Credentials = new NetworkCredential(_senderEmail, _senderPassword);
                smtpClient.EnableSsl = true;

                var mailMessage = new MailMessage(_senderEmail, email, subject, body);
                try
                {
                    await smtpClient.SendMailAsync(mailMessage);
                }
                catch (SmtpException ex)
                {
                    throw new Exception("Error al enviar el correo electrónico", ex);
                }
            }
        }
    }
}
