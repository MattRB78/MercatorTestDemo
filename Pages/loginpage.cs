using Dynamitey.Internal.Optimization;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MercatorTestDemo.Pages
{
    public class Loginpage
    {
        public IWebDriver driver;

        public void pageSetup()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--disable-popup-blocking");
            options.AddArgument("--incognito");
            driver = new ChromeDriver(options);
        }

        public void Navigation(string TargetURL)
        {
            driver.Navigate().GoToUrl(TargetURL);
        }

        internal void enterUsername(string username)
        {
            Console.WriteLine("I enter the username " + username);
            driver.FindElement(By.Id("user-name")).SendKeys(username);
        }

        internal void enterPassword(string password)
        {
            Console.WriteLine("I enter password" + password);
            driver.FindElement(By.Id("password")).SendKeys(password);
            driver.FindElement(By.Id("login-button")).SendKeys(Keys.Enter);
        }
    }
}