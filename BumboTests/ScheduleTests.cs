using System;
using Bumbo.BusinessLogic;
using Bumbo.DataAccess;
using Microsoft.AspNetCore.Identity;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace BumboTests
{
	public class ScheduleTests : IDisposable
	{
		private IWebDriver _driver;
		private LoginSelenium _loginSelenium;
		private UserManager<IdentityUser> _userManager;

		public ScheduleTests(UserManager<IdentityUser> userManager)
		{
			_driver = new ChromeDriver();
			_loginSelenium = new LoginSelenium();
			_driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
			_userManager = userManager;
		}

		[Test]
		public void CreateNewWeek()
		{
			_driver.Navigate()
				.GoToUrl("http://localhost:5000");

			_loginSelenium.Login(_driver);

			_driver.FindElement(By.LinkText("Roosters")).Click();

			int count = _driver.FindElements(By.ClassName("schedule-content")).Count;

			_driver.FindElement(By.Id("addschedule")).Click();

			int newCount = _driver.FindElements(By.ClassName("schedule-content")).Count;

			Assert.AreEqual(count + 1, newCount);
		}

		[TearDown]
		public void Dispose()
		{
			_driver.Quit();
			_driver.Dispose();
			ShiftPlannedLogic shiftPlannedLogic = new ShiftPlannedLogic(_userManager);
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				context.ShiftsPlanned.Remove(shiftPlannedLogic.GetLatestShiftPlanned());
				context.SaveChanges();
				context.Dispose();
			}

			_loginSelenium = null;
			_driver = null;

		}
	}
}
