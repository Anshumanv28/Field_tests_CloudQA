using NUnit.Framework;
using OpenQA.Selenium;

namespace AutomationPracticeFormTests
{
    [TestFixture]
    public class FirstNameFieldTests : BaseFormTest
    {
        private By[] GetFirstNameLocators()
        {
            return new By[]
            {
                By.XPath("//input[@id=(//label[contains(text(), 'First Name')]/@for)]"),
                By.XPath("//label[contains(text(), 'First Name')]/following::input[@placeholder='Name']"),
                By.XPath("//input[@placeholder='Name' and @type='text']"),
                By.Id("fname"),
                By.Name("First Name"),
                By.XPath("//label[@for='fname']/following::input[@type='text']")
            };
        }

        [Test]
        public void TestFirstNameField_ValidName_FieldUpdated()
        {
            var testName = "John";
            var firstNameField = FindElementByMultipleLocators(GetFirstNameLocators());
            
            SafeFillInput(firstNameField, testName);
            
            var actualValue = GetInputValue(firstNameField);
            Assert.That(actualValue, Is.EqualTo(testName));
            Assert.That(IsElementDisplayed(firstNameField), Is.True);
            Assert.That(IsElementEnabled(firstNameField), Is.True);
        }

        [Test]
        public void TestFirstNameField_SpecialCharacters_FieldUpdated()
        {
            var testName = "Jean-Pierre O'Brien";
            var firstNameField = FindElementByMultipleLocators(GetFirstNameLocators());
            
            SafeFillInput(firstNameField, testName);
            
            var actualValue = GetInputValue(firstNameField);
            Assert.That(actualValue, Is.EqualTo(testName));
            Assert.That(actualValue?.Length ?? 0, Is.EqualTo(testName.Length));
        }

        [Test]
        public void TestFirstNameField_VerifyPlaceholder_PlaceholderExists()
        {
            var firstNameField = FindElementByMultipleLocators(GetFirstNameLocators());
            var placeholderText = firstNameField.GetAttribute("placeholder");
            
            Assert.That(placeholderText, Is.Not.Null);
            Assert.That(placeholderText, Is.EqualTo("Name"));
        }
    }
}
