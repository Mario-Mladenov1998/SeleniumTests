

using OpenQA.Selenium;
using System.Security.Cryptography.X509Certificates;

namespace Selenium.Pages
{
    public class CheckoutPage
    {
        private IWebDriver driver;

        public CheckoutPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By firstName = By.Id("first-name");
        private By lastName = By.Id("last-name");
        private By postalCode = By.Id("postal-code");
        private By continueButton = By.Id("continue");
        private By finishButton = By.Id("finish");
        private By successMessage = By.ClassName("complete-header");

        public void FillForm(string first, string last, string zip)
        {
            driver.FindElement(firstName).SendKeys(first);

            driver.FindElement(lastName).SendKeys(last);

            driver.FindElement(postalCode).SendKeys(zip);
        }
        public void Continue()
        {
            driver.FindElement(continueButton).Click();
        }
        public void Finish()
        {
            driver.FindElement(finishButton).Click();
        }
        public string GetSuccessMessage()
        {
            return
                 driver.FindElement(successMessage).Text;
        }
    }
}




