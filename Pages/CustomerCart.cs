using Dynamitey.Internal.Optimization;
using Io.Cucumber.Messages.Types;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Linq;

namespace MercatorTestDemo.Pages
{
    public class CustomerCart
    {
        public IWebDriver browser;

        public CustomerCart(IWebDriver browser)
        {
            this.browser = browser;
        }

        public void verifyCart(double newPriceText)
        {
            browser.FindElement(By.Id("shopping_cart_container")).Click();

            Assert.That(browser.PageSource.Contains((char)newPriceText), Is.True);

            browser.Close();
            browser.Dispose();
            
        }
    }
}