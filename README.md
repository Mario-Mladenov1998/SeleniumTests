
# Selenium Automation Tests – SauceDemo & AutomationExercise

This project contains automated UI tests for SauceDemo and AutomationExercise websites.  
The tests cover core user flows such as authentication, product management, and checkout using Selenium WebDriver and NUnit.

---

## 🔧 Tech Stack

- C#
- Selenium WebDriver
- NUnit
- Page Object Model (POM)

---

## ✅ Test Scenarios

### SauceDemo
- Login with valid credentials
- Login with invalid credentials
- Verify products page loads after login
- Add product to cart
- Remove product from cart
- Sort products by price (Low to High)
- Complete checkout flow (End-to-End)

### AutomationExercise
- Login functionality tests
- Additional UI validation scenarios

---

## 🧱 Project Structure

- **Base**
  - WebDriver setup and teardown

- **Pages**
  - Page Object Model classes (LoginPage, InventoryPage, CartPage, CheckoutPage)

- **Tests**
  - NUnit test classes with test scenarios

---

## ▶️ How to Run

1. Clone the repository
2. Open the solution in Visual Studio
3. Restore NuGet packages (if needed)
4. Run tests using **Test Explorer**

---

## 🎯 Key Highlights

- Implemented Page Object Model for better maintainability
- Covered end-to-end checkout flow
- Added assertions for validation at each step
- Structured test suite for scalability and readability
