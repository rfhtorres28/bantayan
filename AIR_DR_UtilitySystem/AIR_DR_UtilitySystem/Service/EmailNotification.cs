using Microsoft.Identity.Client;
using System.Diagnostics;
using System.Net; // Provides classes, functions for Network Programming (HTTP, SMPT.. etc)
using System.Net.Mail;
using System.Threading.Tasks;

namespace AIR_DR_UtilitySystem.Service
{
    public class EmailNotification
    {   
        public class Result
        {
            public bool success { get; set; } = false;
            public string details { get; set; } = "";
        }

        public static Result SendEmailOperationsNotification(string mailTo, string message, string subject)
        {
            Result result = new Result(); 

            System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
            mail.To.Add(mailTo);
            mail.From = new MailAddress("noreply-fastrak@fastlogistics.com.ph", "noreply-fastrak@fastlogistics.com.ph", System.Text.Encoding.UTF8);
            mail.Subject = subject;
            mail.SubjectEncoding = System.Text.Encoding.UTF8;
            mail.Body = message;
            mail.BodyEncoding = System.Text.Encoding.UTF8;
            mail.IsBodyHtml = true;
            mail.Priority = MailPriority.High;
            SmtpClient client = new SmtpClient();
            client.Credentials = new System.Net.NetworkCredential("noreply-fastrak@fastlogistics.com.ph", "yw4=2VjPTRi%");
            client.Port = 587;
            client.Host = "mail.fastgroup.biz";
            client.EnableSsl = true;
           
            try
            {
                 client.Send(mail);
                 result.success = true;
                 result.details = "Email Sent";
                  
            }
            catch (SmtpException ex)
            {
                SmtpException error = ex;

                result.success = false;
                result.details = error.ToString();
            }

            return result;
        }


    }
}