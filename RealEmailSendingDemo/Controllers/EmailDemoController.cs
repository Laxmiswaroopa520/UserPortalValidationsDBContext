using Microsoft.AspNetCore.Mvc;
using RealEmailSendingDemo.Services;

namespace RealEmailSendingDemo.Controllers
{
 

 
        public class EmailDemoController : Controller
        {
            private readonly EmailService _emailService = new EmailService();

            [HttpGet]
            public IActionResult Index()
            {
                return View();
            }

            [HttpPost]
            public IActionResult Index(string email)
            {
                if (!string.IsNullOrWhiteSpace(email))
                {
                    try
                    {
                        _emailService.SendEmail(email, "Welcome!", "<h3>Welcome to UserPortalPOC!</h3>");
                        ViewBag.Message = "Email sent successfully!";
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Message = "Error sending email: " + ex.Message;
                    }
                }
                return View();
            }
        }
    }

