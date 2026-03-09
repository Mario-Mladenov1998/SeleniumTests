using NuGet.Frameworks;
using NUnit.Framework;
using SeleniumTests.Base;
using SeleniumTests.Pages;

namespace SeleniumTests.Tests
{
    public class SauceDemoTests : BaseTest
    {

        [Test]
        public void Login_With_Valid_Credentials()
        {
            LoginPage loginPage = new LoginPage(driver);
            InventoryPage inventoryPage = new InventoryPage(driver);

            loginPage.Open();

            loginPage.Login("standard_user", "secret_sauce");


            Assert.That(inventoryPage.GetTitle(), Is.EqualTo("Products"));
        }

        [Test]
        public void Add_Product_To_Cart()
        {
            LoginPage loginPage = new LoginPage(driver);
            InventoryPage inventoryPage = new InventoryPage(driver);

            loginPage.Open();
            loginPage.Login("standard_user", "secret_sauce");

            inventoryPage.AddProductToCart();
            inventoryPage.OpenCart();

            Assert.That(inventoryPage.GetCartItem(), Does.Contain("Sauce Labs"));
        }

        [Test]
        public void Remove_Product_From_Cart()
        {
            LoginPage loginPage = new LoginPage(driver);
            InventoryPage inventoryPage = new InventoryPage(driver);

            loginPage.Open();
            loginPage.Login("standard_user", "secret_sauce");

            inventoryPage.AddProductToCart();
            inventoryPage.RemoveProduct();
            inventoryPage.OpenCart();

            Assert.That(inventoryPage.IsCartEmpty(), Is.True);

        }
    }
}


        

    