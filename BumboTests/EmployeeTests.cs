using System;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace BumboTests
{
	public class EmployeeTests : IDisposable
	{
		private readonly IWebDriver _driver;

		public EmployeeTests()
		{
			_driver = new ChromeDriver();
			_driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
		}

		[Test]
		[Ignore("Selenium Test")]
		public void CreateEmployeeTestAssertAlreadyExists()
		{
			_driver.Navigate()
				.GoToUrl("http://localhost:5000");

			try
			{
				_driver.FindElement(By.Id("details-button")).Click();
				_driver.FindElement(By.Id("proceed-link")).Click();
			}
			catch (NoSuchElementException)
			{ }

			_driver.FindElement(By.LinkText("Login")).Click();

			_driver.FindElement(By.Name("Input.Email")).SendKeys("manager@example.com");
			_driver.FindElement(By.Name("Input.Password")).SendKeys("Test1234-");
			_driver.FindElement(By.Id("login-submit")).Click();

			_driver.FindElement(By.LinkText("Werknemers")).Click();

			FillEmployeeForm();
			FillEmployeeForm();

			string errorText = _driver.FindElement(By.Id("error")).Text;
			Assert.AreEqual(errorText, "Een account bestaat al met dit emailadres");

		}

		private void FillEmployeeForm()
		{
			((IJavaScriptExecutor) _driver).ExecuteScript("document.getElementById('newEmployee').click();");
			_driver.FindElement(By.Id("FirstName")).SendKeys("Tester");
			_driver.FindElement(By.Id("Infix")).SendKeys("de");
			_driver.FindElement(By.Id("LastName")).SendKeys("Tester");
			IJavaScriptExecutor js = _driver as IJavaScriptExecutor;
			js.ExecuteScript("document.getElementById('BirthDate').value = '2020-11-18'");
			_driver.FindElement(By.Id("PostalCode")).SendKeys("1234 AB");
			_driver.FindElement(By.Id("HouseNumber")).SendKeys("12A");
			_driver.FindElement(By.Id("PhoneNumber")).SendKeys("0612345678");
			_driver.FindElement(By.Id("Email")).SendKeys("test@example.com");
			js.ExecuteScript("document.getElementById('EmploymentDate').value = '2020-11-19'");
			_driver.FindElement(By.Id("Scale")).SendKeys("1");
			_driver.FindElement(By.Id("password")).SendKeys("Test1234-");
			_driver.FindElement(By.Id("verifyPassword")).SendKeys("Test1234-");
			_driver.FindElement(By.Id("submit")).Click();
		}

		[TearDown]
		public void Dispose()
		{
			_driver.Quit();
			_driver.Dispose();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee employee = context.Employees.Where(e => e.Email == "test@example.com").Include(e => e.User).FirstOrDefault();
				if (employee != null)
				{
					IdentityUser user = employee.User;
					context.Remove(user);
					context.Remove(employee);
					context.SaveChanges();
				}
				context.Dispose();
			}
		}
	}
}
