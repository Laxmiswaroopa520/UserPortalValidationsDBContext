// for sending real emails

    using System.Threading.Tasks;

    namespace UserPortalValdiationsDBContext.Interfaces
    {
        public interface IEmailService
        {
            Task SendEmailAsync(string to, string subject, string body);
        }
    }


