using Microsoft.AspNetCore.Mvc;
using UserPortalValdiationsDBContext.Interfaces;
using UserPortalValdiationsDBContext.Models;

namespace UserPortalValdiationsDBContext.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;
        private readonly IEmailService _emailService;

        public ContactController(IContactService contactService, IEmailService emailService)
        {
            _contactService = contactService;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            ViewBag.Contacts = _contactService.GetAllContacts();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(ContactModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Contacts = _contactService.GetAllContacts();
                return View(model);
            }

            // Save contact message in DB
            _contactService.AddContact(model);

            // Send real email
            await _emailService.SendEmailAsync(
                model.Email,
                "Thank you for contacting us!",
                $"<p>Hi,</p><p>Your message was received:</p><p><b>{model.Message}</b></p><p>We will respond soon.</p>"
            );

            ViewBag.Message = "Message sent successfully! A confirmation email has been sent.";
            ViewBag.Contacts = _contactService.GetAllContacts();

            return View();
        }
    }
}




/*using Microsoft.AspNetCore.Mvc;
using UserPortalValdiationsDBContext.Interfaces;
using UserPortalValdiationsDBContext.Models;

namespace UserPortalValdiationsDBContext.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        public IActionResult Index()
        {
            ViewBag.Contacts = _contactService.GetAllContacts();
            return View();
        }

        [HttpPost]
        public IActionResult Index(ContactModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Contacts = _contactService.GetAllContacts();
                return View(model);
            }

            _contactService.AddContact(model);
            ViewBag.Message = "Message sent!";
            ViewBag.Contacts = _contactService.GetAllContacts();
            return View();
        }
    }
}
*/