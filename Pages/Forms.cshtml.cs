using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Mail;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;

public class FormsModel : PageModel
{
    // Quote Form
    [BindProperty, Required] public required string BusinessName { get; set; }
    [BindProperty, Required] public required string ServiceType { get; set; }
    [BindProperty, Required] public required string InventorySize { get; set; }
    [BindProperty, Required] public required string ContactEmail { get; set; }

    // Consultation Form
    [BindProperty, Required] public required string FullName { get; set; }
    [BindProperty, Required] public required string Company { get; set; }
    [BindProperty, Required] public required string PreferredDate { get; set; }
    [BindProperty, Required] public required string PreferredTime { get; set; }
    [BindProperty, Required] public required string PhoneNumber { get; set; }
    
    public void OnGet() { }

    public IActionResult OnPostQuote()
    {
        string to = "st10086214@rcconnect.edu.za"; 
        string subject = "New Quick Quote Request";
        string body = $"Business Name: {BusinessName}\nService: {ServiceType}\nInventory Size: {InventorySize}\nEmail: {ContactEmail}";

        bool success = SendEmail(to, subject, body);
        if (success)
            return new JsonResult(new { success = true });
        return new JsonResult(new { success = false });
    }

    public IActionResult OnPostConsultation()
    {
        string to = "st10086214@rcconnect.edu.za";
        string subject = "New Consultation Request";
        string body = $"Name: {FullName}\nCompany: {Company}\nPreferred Date: {PreferredDate}\nPreferred Time: {PreferredTime}\nPhone: {PhoneNumber}";

        bool success = SendEmail(to, subject, body);
        if (success)
            return new JsonResult(new { success = true });
        return new JsonResult(new { success = false });
    }

    private bool SendEmail(string to, string subject, string body)
    {
        try
        {
            using (var client = new SmtpClient("smtp.gmail.com", 587)) // example: Gmail SMTP
            {
                client.Credentials = new System.Net.NetworkCredential("st10086214@rcconnect.edu.za", "YOUR_APP_PASSWORD_HERE"); // CHANGE
                client.EnableSsl = true;

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("st10086214@rcconnect.edu.za");
                mail.To.Add(to);
                mail.Subject = subject;
                mail.Body = body;

                client.Send(mail);
            }
            return true;
        }
        catch
        {
            return false;
        }
    }
}
