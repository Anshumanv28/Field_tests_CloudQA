using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace AutomationPracticeFormTests
{
    public abstract class BaseFormTest
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;
        private const int DefaultTimeout = 10;
        private const string FormUrl = "http://app.cloudqa.io/home/AutomationPracticeForm";

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            
            driver = new ChromeDriver(options);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(DefaultTimeout));
            
            driver.Navigate().GoToUrl(FormUrl);
            wait.Until(d => d.FindElement(By.Id("automationtestform")) != null);
        }

        [TearDown]
        public void Teardown()
        {
            driver?.Quit();
            driver?.Dispose();
        }

        // Try multiple locators until one works - makes tests more resilient
        protected IWebElement FindElementByMultipleLocators(params By[] locators)
        {
            foreach (var locator in locators)
            {
                try
                {
                    var element = driver.FindElement(locator);
                    if (element != null)
                    {
                        return element;
                    }
                }
                catch (NoSuchElementException)
                {
                    continue;
                }
            }

            throw new NoSuchElementException(
                $"Element not found using any of the {locators.Length} provided locators");
        }

        protected IWebElement WaitForElementVisible(By locator)
        {
            try
            {
                return wait.Until(driver =>
                {
                    var element = driver.FindElement(locator);
                    return element != null && element.Displayed ? element : null;
                });
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException(
                    $"Element not visible within {DefaultTimeout} seconds: {locator}");
            }
        }

        protected void SafeFillInput(IWebElement element, string value)
        {
            element.Clear();
            element.SendKeys(value);
            
            // Double check the value was actually entered
            var inputValue = element.GetAttribute("value");
            Assert.That(inputValue, Is.EqualTo(value), 
                $"Input value mismatch - Expected: '{value}', Got: '{inputValue}'");
        }

        protected string? GetInputValue(IWebElement element)
        {
            return element.GetAttribute("value");
        }

        protected bool IsElementDisplayed(IWebElement element)
        {
            return element.Displayed;
        }

        protected bool IsElementEnabled(IWebElement element)
        {
            return element.Enabled;
        }
    }
}
