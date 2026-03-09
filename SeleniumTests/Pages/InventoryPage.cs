using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumTests.Pages
{
    public class InventoryPage
    {
        private IWebDriver driver;

        public InventoryPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By productsTitle = By.ClassName("title");
        private By addBackPackButton = By.Id("add-to-cart-sauce-labs-backpack");
        private By cartIcon = By.ClassName("shopping_cart_link");
        private By cartItem = By.ClassName("inventory_item_name");
        private By removeButton = By.Id("remove-sauce-labs-backpack");
        private By cartBadge = By.ClassName("shopping-cart_badge");

        public string GetTitle()
        {
            return
                driver.FindElement(productsTitle).Text;
        }

        public void AddProductToCart()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(addBackPackButton)).Click();
        }

        public void OpenCart()
        {
            driver.FindElement(cartIcon).Click();
        }

        public string GetCartItem()

        {
            return driver.FindElement(cartItem).Text;

        }

        public void RemoveProduct()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.FindElement(removeButton)).Click();
        }

        public bool IsCartEmpty()
        {
            return driver.FindElements(cartBadge).Count == 0;
        }
    }
}

