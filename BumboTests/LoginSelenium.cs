using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace BumboTests
{
	public class LoginSelenium
	{


		public void Login(IWebDriver driver)
		{
			try
			{
				driver.FindElement(By.Id("details-button")).Click();
				driver.FindElement(By.Id("proceed-link")).Click();
			}
			catch (NoSuchElementException)
			{ }

			driver.FindElement(By.LinkText("Login")).Click();

			driver.FindElement(By.Name("Input.Email")).SendKeys("manager@example.com");
			driver.FindElement(By.Name("Input.Password")).SendKeys("Test1234-");
			driver.FindElement(By.Id("login-submit")).Click();
			driver.FindElement(By.LinkText("Werknemers")).Click();
		}
	}
}
