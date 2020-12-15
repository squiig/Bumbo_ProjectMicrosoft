using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic.Helpers
{
	public class EmailHelper
	{
		public void SendEmail()
		{
			SmtpClient smtpClient = new SmtpClient("mail.MyWebsiteDomainName.com", 25);

			smtpClient.Credentials = new System.Net.NetworkCredential("info@MyWebsiteDomainName.com", "myIDPassword");
			// smtpClient.UseDefaultCredentials = true; // uncomment if you don't want to use the network credentials
			smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
			smtpClient.EnableSsl = true;
			MailMessage mail = new MailMessage();

			//Setting From , To and CC
			mail.From = new MailAddress("info@MyWebsiteDomainName", "MyWeb Site");
			mail.To.Add(new MailAddress("info@MyWebsiteDomainName"));
			mail.CC.Add(new MailAddress("MyEmailID@gmail.com"));

			smtpClient.Send(mail);
		}

		public static void CreateTestMessage2(string server)
		{
			string to = "jane@contoso.com";
			string from = "ben@contoso.com";

			MailMessage message = new MailMessage(from, to)
			{
				Subject = "Using the new SMTP client.",
				Body = @"Using this new feature, you can send an email message from an application very easily."
			};

			SmtpClient client = new SmtpClient(server);

			// Credentials are necessary if the server requires the client
			// to authenticate before it will send email on the client's behalf.
			client.UseDefaultCredentials = true;

			try
			{
				client.Send(message);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Exception caught in CreateTestMessage2(): {0}",
					ex.ToString());
			}
		}
	}
}
