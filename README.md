# Automation Practice Form Tests

Selenium tests for the automation practice form at `app.cloudqa.io/home/AutomationPracticeForm`.

## What's Being Tested

Tests cover three form fields:

- **Email** - email input validation
- **First Name** - text input with special characters
- **Country** - country name input

Each field has 3 tests, so 9 tests total.

## How It Works

The tests use a fallback locator strategy. Instead of relying on a single way to find elements (like by ID), each field has multiple locators that are tried in order until one works.

For example, the email field tries these locators in order:

1. **Label's `for` attribute → input `id`** - Finds the label that says "Email", gets its `for` attribute value, then finds the input with that ID. This is the most reliable because it uses the semantic HTML relationship between labels and inputs.

2. **Label text + following input with placeholder** - Finds the "Email" label, then looks for any input that comes after it in the HTML with placeholder="Email". Works even if they're in different containers.

3. **Just the placeholder** - Simple fallback that just finds any input with placeholder="Email". Works if the label moves or changes.

4. **By ID** - Fast lookup by the element's ID attribute. Quick but breaks if developers change the ID.

5. **By name attribute** - Finds the input by its `name` attribute. Useful if ID and placeholder both change.

6. **CSS selector** - Last resort using CSS selector syntax. Combines multiple attributes as a fallback.

This means if the page structure changes or IDs get updated, the tests still work because they'll fall back to other locators. The first one that finds the element wins.

## Running the Tests

```bash
# Build the project
dotnet build

# Run all tests
dotnet test

# Run with more details
dotnet test --verbosity normal
```

## Requirements

- .NET SDK
- Chrome browser (for Selenium WebDriver)
- Selenium.WebDriver and Selenium.Chrome.WebDriver packages (already in the project)

## Test Structure

- `BaseFormTest.cs` - Base class with common setup and helper methods
- `EmailFieldTests.cs` - Email field tests
- `FirstNameFieldTests.cs` - First name field tests
- `CountryFieldTests.cs` - Country field tests

Each test class inherits from `BaseFormTest` which handles:

- Opening Chrome and navigating to the form
- Finding elements using the fallback locator strategy
- Filling input fields safely
- Cleaning up after tests
