using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using backend_asp_template.Helpers.Constants;
using backend_asp_template.Interfaces.Service;

namespace backend_asp_template.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly string _smtpEmail, _smtpHost, _smtpPassword;
        private readonly int _smtpPort;

        public EmailSender(IConfiguration config, IWebHostEnvironment env)
        {
            if (env.IsProduction())
            {
                this._smtpEmail = config[CoreConstant.ENV_SMTP_EMAIL_ADDRESS]!;
                this._smtpHost = config[CoreConstant.ENV_SMTP_HOST]!;
                this._smtpPassword = config[CoreConstant.ENV_SMTP_PASSWORD]!;
                this._smtpPort = int.Parse(config[CoreConstant.ENV_SMTP_PORT]!);
            }
            else
            {
                DotNetEnv.Env.Load();
                this._smtpEmail = Environment.GetEnvironmentVariable(CoreConstant.ENV_SMTP_EMAIL_ADDRESS)!;
                this._smtpHost = Environment.GetEnvironmentVariable(CoreConstant.ENV_SMTP_HOST)!;
                this._smtpPassword = Environment.GetEnvironmentVariable(CoreConstant.ENV_SMTP_PASSWORD)!;
                this._smtpPort = int.Parse(Environment.GetEnvironmentVariable(CoreConstant.ENV_SMTP_PORT)!);
            }
        }

        public Task SendEmailAsync(string to, string subject, string message)
        {
            var client = new SmtpClient(_smtpHost, _smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_smtpEmail, _smtpPassword)
            };

            var mailMessage = new MailMessage(from: _smtpEmail, to: to, subject, message)
            {
                IsBodyHtml = true
            };

            return client.SendMailAsync(mailMessage);
        }
    }
}