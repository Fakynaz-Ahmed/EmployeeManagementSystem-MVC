using System.Net;
using System.Net.Mail;

namespace Demo.Presentation.Utilities
{
    public  static class EmailSettings
    {
        //method to send email
        public static void SendEmail(Email email)
        {
            //Host to help me to send an Email(client)
            var client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            //assign in it my account that it will send through it the email(Subject,body) to the user's Email 
            client.Credentials = new NetworkCredential("fakyahmed4@gmail.com", "nposothzgevzqgle");
            //SEND Email
            client.Send("fakyahmed4@gmail.com", email.To, email.Subject, email.Body);

        }
    }
}
