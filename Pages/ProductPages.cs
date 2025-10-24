using Dynamitey.Internal.Optimization;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MercatorTestDemo.Pages
{
   public class ProductPages
    {
        public IWebDriver browser;

        public ProductPages(IWebDriver browser)
        {
            this.browser = browser;
        }

        public void waitForPageLoad(string products)
        {
            Thread.Sleep(1000);
            Console.WriteLine("I see the" + products + " page");
            Assert.That(browser.PageSource.Contains(products), Is.True);
        }

        public double selectItemOnPage(string value, double oldPriceText)
        {
            Console.WriteLine("I select the " + value + " price item on the page");

            int locator = 0;
            for (int i = 1; i <= 6; i++)
            {
                var xpath = "//*[@id='inventory_container']/div/div[" + i + "]/div[2]/div[2]/div";
                string price = browser.FindElement(By.XPath(xpath)).Text;
                if (price == null)
                    throw new InvalidOperationException($"Price element not found for item {i}.");

                double priceText = Convert.ToDouble(price.TrimStart('$'));

                if (oldPriceText < priceText)
                {
                    oldPriceText = priceText;
                    locator = i;
                }

                Console.WriteLine($"Current highest: {oldPriceText}, This price: {priceText}, Locator: {locator}");
            }

            var addToCart = $"/html/body/div/div/div/div[2]/div/div/div/div[{locator}]/div[2]/div[2]/button";
            browser.FindElement(By.XPath(addToCart))?.Click();

            return oldPriceText;
        }
    }
}