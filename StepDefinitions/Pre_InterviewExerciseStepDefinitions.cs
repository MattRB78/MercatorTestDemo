using MercatorTestDemo.Pages;
using Dynamitey.Internal.Optimization;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace MercatorTestDemo.StepDefinitions
{
    [Binding] 
    public class Pre_InterviewExerciseStepDefinitions
    {
        private IWebDriver driver;
        private Loginpage loginPage;
        private ProductPages productPages;
        private CustomerCart customerCart;
        double oldPriceText = 0.00;
        double newPriceText = 99.00;

        [Given("I navigate to the URL {string}")]
        public void GivenINavigateToTheURL(string TargetURL)
        {
            loginPage = new Loginpage();
            loginPage.pageSetup();
            loginPage.Navigation(TargetURL);
        }

        [Given("I login using the username {string}")]
        public void GivenILoginUsingTheUsername(string username)
        {
            loginPage.enterUsername(username);       
        }

        [Given("the password {string}")]
        public void GivenThePassword(string password)
        {
            loginPage.enterPassword(password);
        }

        [When("I see the {string} page")]
        public void WhenISeeThePage(string products)
        {
            productPages = new ProductPages(loginPage.browser);
            productPages.waitForPageLoad(products);
        }

        [Then("I select the {string} price item on the page")]
        public void ThenISelectThePriceItemOnThePage(string value)
        {
            oldPriceText = productPages.selectItemOnPage(value, oldPriceText);

            newPriceText = oldPriceText;

            Console.WriteLine("Old Price Text is: " + oldPriceText);
            Console.WriteLine("New Price Text is: " + newPriceText);
        }

        [Then("I {string} the item to my cart")]
        public void ThenITheItemToMyCart(string add)
        {
            if (customerCart == null)
            {
                customerCart = new CustomerCart(loginPage.browser);
            }
            customerCart.verifyCart(newPriceText);
        }
    }
}
