using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class EmailService
    {
        public static bool SendEmail(string to, string subject, string body)
        {
            try
            {
                var message = new MailMessage("AppointmentCare@gmail.com", to);
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = true;
                var smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("researchaiub77@gmail.com", "clkv vpnc gbgc ytey");
                smtp.EnableSsl = true;
                smtp.Send(message);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static bool SendWelcomeEmail(string to, string name, string userType)
        {
            string subject = "Welcome to Appointment Care!";
            string body = $"<h1>Welcome, {name}!</h1><p>Thank you for registering as a {userType} with Appointment Care. We're excited to have you on board!</p><p>Best regards,<br/>The Appointment Care Team</p>";
            return SendEmail(to, subject, body);

        }
        public static bool SendPaymentEmail(string to, string name, decimal amount, DateTime date)
        {
            string subject = "Payment Confirmation - Appointment Care";
            string body = $"<h1>Payment Confirmation</h1><p>Dear {name},</p><p>We have received your payment of ${amount} on {date.ToString("MMMM dd, yyyy")}.</p><p>Thank you for choosing Appointment Care!</p><p>Best regards,<br/>The Appointment Care Team</p>";
            return SendEmail(to, subject, body);
        }
    }
}
