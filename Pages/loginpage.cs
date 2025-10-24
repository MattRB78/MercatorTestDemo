using Dynamitey.Internal.Optimization;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MercatorTestDemo.Pages
{
    public class Loginpage
    {
        public IWebDriver browser;

        public void pageSetup()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--disable-popup-blocking");
            options.AddArgument("--incognito");
            browser = new ChromeDriver(options);
        }

        public void Navigation(string TargetURL)
        {
            browser.Navigate().GoToUrl(TargetURL);
        }

        internal void enterUsername(string username)
        {
            Console.WriteLine("I enter the username " + username);
            browser.FindElement(By.Id("user-name")).SendKeys(username);
        }

        internal void enterPassword(string password)
        {
            Console.WriteLine("I enter password" + password);
            browser.FindElement(By.Id("password")).SendKeys(password);
            browser.FindElement(By.Id("login-button")).SendKeys(Keys.Enter);
        }
    }
}