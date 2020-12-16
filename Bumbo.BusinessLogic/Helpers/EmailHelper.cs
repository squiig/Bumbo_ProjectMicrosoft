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
		public const string DEFAULT_FROM_ADDRESS = "noreply.bumbo@gmail.com";

		public void SendEmail(string to, string subject, string body)
		{
			using SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587)
			{
				Credentials = new System.Net.NetworkCredential(DEFAULT_FROM_ADDRESS,
					"3p&aA\"4nd\\K~Ye{q]*X,qyR'h=fs9,*p8N[}JGh["),
				EnableSsl = true
			};

			MailMessage mail = new MailMessage(DEFAULT_FROM_ADDRESS, to, subject, body);

			smtpClient.Send(mail);
		}
	}
}
