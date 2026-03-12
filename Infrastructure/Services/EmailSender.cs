using System;
using System.Collections.Generic;
using System.Text;
using UseCase.Interfaces;

namespace Infrastructure.Services
{
    public class EmailSender: IEmailSender
    {
        public Task SendEmailAsync(string toEmail, string subject, string bodyMessage)
        {
            // TODO: Wire this up to actual email sending logic via SendGrid, local SMTP, etc.
            return Task.CompletedTask;
        }
    }
}
