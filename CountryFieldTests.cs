using NUnit.Framework;
using OpenQA.Selenium;

namespace AutomationPracticeFormTests
{
    [TestFixture]
    public class CountryFieldTests : BaseFormTest
    {
        private By[] GetCountryLocators()
        {
            return new By[]
            {
                By.XPath("//input[@id=(//label[contains(text(), 'Country')]/@for)]"),
                By.XPath("//label[contains(text(), 'Country')]/following::input[@placeholder='Country']"),
                By.XPath("//input[@placeholder='Country' and @type='text']"),
                By.Id("country"),
                By.Name("Country"),
                By.XPath("//label[@for='country']/following::input[@type='text']")
            };
        }

        [Test]
        public void TestCountryField_ValidCountry_FieldUpdated()
        {
            var testCountry = "India";
            var countryField = FindElementByMultipleLocators(GetCountryLocators());
            
            SafeFillInput(countryField, testCountry);
            
            var actualValue = GetInputValue(countryField);
            Assert.That(actualValue, Is.EqualTo(testCountry));
            Assert.That(IsElementDisplayed(countryField), Is.True);
            Assert.That(IsElementEnabled(countryField), Is.True);
        }

        [Test]
        public void TestCountryField_DifferentCountry_FieldUpdated()
        {
            var country1 = "United States";
            var country2 = "United Kingdom";
            var countryField = FindElementByMultipleLocators(GetCountryLocators());
            
            SafeFillInput(countryField, country1);
            Assert.That(GetInputValue(countryField), Is.EqualTo(country1));
            
            SafeFillInput(countryField, country2);
            
            var actualValue = GetInputValue(countryField);
            Assert.That(actualValue, Is.EqualTo(country2));
        }

        [Test]
        public void TestCountryField_VerifyPlaceholder_PlaceholderCorrect()
        {
            var countryField = FindElementByMultipleLocators(GetCountryLocators());
            var placeholder = countryField.GetAttribute("placeholder");
            
            Assert.That(placeholder, Is.Not.Null);
            Assert.That(placeholder, Is.EqualTo("Country"));
        }
    }
}
