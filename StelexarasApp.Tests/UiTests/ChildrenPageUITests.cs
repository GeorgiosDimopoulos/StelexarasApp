using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace StelexarasApp.Tests.UITests
{
    public class ChildrenPageUITests : IDisposable
    {
        private readonly IWebDriver _driver;

        public ChildrenPageUITests()
        {
            _driver = new ChromeDriver();
        }

        [Fact(Skip = "Temporarily ignoring this test")]
        public void CreatePage_ShouldLoadSuccessfully()
        {
            // Arrange
            _driver.Navigate().GoToUrl("http://localhost:5000/Children/Create");

            // Act
            var pageTitle = _driver.Title;

            // Assert
            Assert.Equal("Create Children - StelexarasApp", pageTitle);
        }

        [Fact(Skip = "Temporarily ignoring this test")]
        public void IndexPage_ShouldLoadSuccessfully()
        {
            // Arrange
            _driver.Navigate().GoToUrl("http://localhost:5000/Children/Index");

            // Act
            var pageTitle = _driver.Title;

            // Assert
            Assert.Equal("Children - StelexarasApp", pageTitle);
        }

        [Fact(Skip = "Temporarily ignoring this test")]
        public void CreatePage_ShouldCreateNewChildren()
        {
            // Arrange
            _driver.Navigate().GoToUrl("http://localhost:5000/Children/Create");

            // Act
            _driver.FindElement(By.Id("Name")).SendKeys("Test Children");
            _driver.FindElement(By.Id("Description")).SendKeys("Test Description");
            _driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            // Assert
            var successMessage = _driver.FindElement(By.CssSelector(".alert-success")).Text;
            Assert.Contains("has been created", successMessage);
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}
