using Dynamitey.Internal.Optimization;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MercatorTestDemo.Pages
{
    public class CustomerCart
    {
        public IWebDriver driver;

        public CustomerCart(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void verifyCart(double newPriceText)
        {
            driver.FindElement(By.Id("shopping_cart_container")).Click();
            var price = driver.FindElement(By.XPath("//*[@id='cart_contents_container']/div/div[1]/div[3]/div[2]/div[2]/div")).Text;
            var basketPrice = (price.TrimStart('$'));
            double NewBasketPrice = Convert.ToDouble(basketPrice);

            if (Equals(NewBasketPrice, newPriceText))
            {
                Console.WriteLine("Pass");
            }
            else
            {
                Console.WriteLine("Fail");
            }
            driver.Close();
            driver.Dispose();
            
        }
    }
}