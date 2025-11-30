using NUnit.Framework;
using OpenQA.Selenium;

namespace AutomationPracticeFormTests
{
    [TestFixture]
    public class EmailFieldTests : BaseFormTest
    {
        // Multiple locators as fallbacks - in case the page structure changes
        private By[] GetEmailLocators()
        {
            return new By[]
            {
                // Best: uses label's for attribute
                By.XPath("//input[@id=(//label[contains(text(), 'Email')]/@for)]"),
                
                // Good: label text + following input
                By.XPath("//label[contains(text(), 'Email')]/following::input[@placeholder='Email']"),
                
                // Fallback: just placeholder
                By.XPath("//input[@placeholder='Email' and @type='text']"),
                
                // Fast but breaks if ID changes
                By.Id("email"),
                
                // Last resort options
                By.Name("Email"),
                By.CssSelector("input.form-control[type='text'][placeholder='Email']")
            };
        }

        [Test]
        public void TestEmailField_ValidEmail_FieldUpdated()
        {
            var testEmail = "test@example.com";
            var emailField = FindElementByMultipleLocators(GetEmailLocators());
            
            SafeFillInput(emailField, testEmail);
            
            var actualValue = GetInputValue(emailField);
            Assert.That(actualValue, Is.EqualTo(testEmail));
            Assert.That(IsElementDisplayed(emailField), Is.True);
            Assert.That(IsElementEnabled(emailField), Is.True);
        }

        [Test]
        public void TestEmailField_OnPageLoad_FieldEmpty()
        {
            var emailField = FindElementByMultipleLocators(GetEmailLocators());
            var initialValue = GetInputValue(emailField);
            
            Assert.That(string.IsNullOrEmpty(initialValue), Is.True);
        }

        [Test]
        public void TestEmailField_Clear_FieldBecomesEmpty()
        {
            var testEmail = "test@example.com";
            var emailField = FindElementByMultipleLocators(GetEmailLocators());
            
            SafeFillInput(emailField, testEmail);
            Assert.That(GetInputValue(emailField), Is.EqualTo(testEmail));
            
            emailField.Clear();
            
            var clearedValue = GetInputValue(emailField);
            Assert.That(string.IsNullOrEmpty(clearedValue), Is.True);
        }
    }
}
