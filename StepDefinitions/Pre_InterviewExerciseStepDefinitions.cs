using Dynamitey.Internal.Optimization;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;



namespace MercatorTestDemo.StepDefinitions
{
[Binding] 
    public class Pre_InterviewExerciseStepDefinitions
    {
        private IWebDriver driver;
        double oldPriceText = 0.00;
        [Given("I navigate to the URL {string}")]
        public void GivenINavigateToTheURL(string TargetURL)
        {
            Console.WriteLine("I navigate to the URL" + TargetURL);
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--disable-popup-blocking");
            options.AddArgument("--incognito");
            driver = new ChromeDriver(options);
            //driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(TargetURL);
            

        }

        [Given("I login using the username {string}")]
        public void GivenILoginUsingTheUsername(string username)
        {
            Console.WriteLine("I enter the username "+username);
            driver.FindElement(By.Id("user-name")).SendKeys(username);
            
        }

        [Given("the password {string}")]
        public void GivenThePassword(string password)
        {
            Console.WriteLine("I enter password"+ password);
            driver.FindElement(By.Id("password")).SendKeys(password);
            driver.FindElement(By.Id("login-button")).SendKeys(Keys.Enter);
        }

            [When("I see the {string} page")]
        public void WhenISeeThePage(string products)
        {
            Thread.Sleep(1000);
            
            Console.WriteLine("I see the"+products+" page");
            Assert.That(driver.PageSource.Contains(products), Is.True);
        }

        [Then("I select the {string} price item on the page")]
        public void ThenISelectThePriceItemOnThePage(string value)
        {
            Console.WriteLine("I select the "+value+ " price item on the page");
            
            int locator = 0;
            for (int i = 1; i <= 6; i++)
            {
                Console.WriteLine(i);
                var xpath = "//*[@id=\'inventory_container\']/div/div[" + i + "]/div[2]/div[2]/div";

                string price = driver.FindElement(By.XPath(xpath)).Text;
                var pricetrimmed = (price.TrimStart('$'));

            double priceText = Convert.ToDouble(pricetrimmed);
            

            if (oldPriceText < priceText)
            {
                oldPriceText = priceText;
                locator = i;
            }
            Console.WriteLine(oldPriceText);
            Console.WriteLine(priceText);
            Console.WriteLine(locator);
            }

            var AddToCart = "/html/body/div/div/div/div[2]/div/div/div/div["+locator+"]/div[2]/div[2]/button";
            driver.FindElement(By.XPath(AddToCart)).Click();
        }

        [Then("I {string} the item to my cart")]
        public void ThenITheItemToMyCart(string add)
        {
            Console.WriteLine("I " + add + " the item to my cart");
            driver.FindElement(By.Id("shopping_cart_container")).Click();
           // throw new PendingStepException();
           var price= driver.FindElement(By.XPath("//*[@id=\'cart_contents_container\']/div/div[1]/div[3]/div[2]/div[2]/div")).Text;
           var basketPrice = (price.TrimStart('$'));
            double NewBasketPrice = Convert.ToDouble(basketPrice);


           if (Equals(NewBasketPrice, oldPriceText))
               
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
