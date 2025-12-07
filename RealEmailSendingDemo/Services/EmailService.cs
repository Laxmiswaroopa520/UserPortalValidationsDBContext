namespace RealEmailSendingDemo.Services
{
    // Services/EmailService.cs
    using MailKit.Net.Smtp;
    using MimeKit;
    using System.Net.Mail;
        public class EmailService
        {
            private readonly string _smtpServer = "smtp.gmail.com";
            private readonly int _port = 587;
            private readonly string _fromEmail = "suseelabanadaru2@gmail.com"; // your email
            
            private readonly string _password = "kgtn imnl ctjg wmgu"; // use the app password here


        public void SendEmail(string toEmail, string subject, string body)
            {
                var emailMessage = new MimeMessage();
                emailMessage.From.Add(new MailboxAddress("UserPortalPOC", _fromEmail));
                emailMessage.To.Add(new MailboxAddress("", toEmail));
                emailMessage.Subject = subject;
                emailMessage.Body = new TextPart("html") { Text = body };

            using (var client = new MailKit.Net.Smtp.SmtpClient())

            {
                client.Connect(_smtpServer, _port, MailKit.Security.SecureSocketOptions.StartTls);
                    client.Authenticate(_fromEmail, _password);
                    client.Send(emailMessage);
                    client.Disconnect(true);
                }
            }
        }
    }


