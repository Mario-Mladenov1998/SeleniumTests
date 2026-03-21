

using OpenQA.Selenium;

namespace SeleniumTests.Pages
{
    public class CartPage
    {
        private IWebDriver driver;

        public CartPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By checkoutButton = By.Id("checkout");

        public void ClickCheckout()
        {
            driver.FindElement(checkoutButton).Click();
        }
    }
}