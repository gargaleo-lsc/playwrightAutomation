-----

# Prometheus Automation Framework

This is a robust UI automation framework built using C\#, .NET 8.0, and Playwright, following the Page Object Model (POM) design pattern. It uses NUnit for test execution and ExtentReports for detailed reporting.

-----

## ✨ Key Features

  * Technology Stack: Built with C\# and targets .NET 8.0.
  * Automation Library: Uses [Microsoft.Playwright.NUnit](https://www.nuget.org/packages/Microsoft.Playwright.NUnit) for reliable browser automation.
  * Testing Framework: Utilizes [NUnit](https://nunit.org/) for test definition and execution.
  * Reporting: Integrates [ExtentReports](http://extentreports.com/) to generate detailed, time-stamped HTML test reports.
  * Configuration: All environment settings (URL, browser, headless mode) are managed via appsettings.json.

-----

## ⚙️ Prerequisites

  * .NET 8.0 SDK: Required to build and run the project.

  * Playwright Browsers: The necessary browser binaries (Chromium, Firefox, WebKit) must be installed.

    ```bash
    # Run this command once after restoring packages
    playwright install
    ```

-----

## 🚀 Getting Started

### 1\. Setup

1.  Clone the repository.

2.  Navigate to the project directory.

3.  Restore NuGet packages:

    ```bash
    dotnet restore
    ```

### 2\. Configuration

All test execution parameters are controlled via the appsettings.json file located in the project root.

```json
{
  "AppSettings": {
    "Url": "http://www.google.com/", 
    "Browser": "msedge", 
    "Headless": false,
    "SlowMo": 600,
    "UserAgent": "..."
  }
}
```

Key configuration fields:

  * Url: The base URL for navigation.
  * Browser: Specify the browser channel (chromium, firefox, webkit, or a specific channel like msedge).
  * Headless: Set to true to run tests without a visible browser UI.
  * SlowMo: Delay operations by a set number of milliseconds for debugging.

### 3\. Running Tests

Tests can be executed via the command line or an IDE (like Visual Studio or Rider).

#### Command Line (CLI)

To run all tests in the project:

```bash
dotnet test
```

To run a specific test method:

```bash
dotnet test --filter "FullyQualifiedName=PrometheusAutomation.Tests.PrometheusTests.VerifyContactUsRequiredFields"
```

-----

## 📂 Framework Structure

The framework adheres to the Page Object Model (POM) pattern:

| Directory | Purpose |
| :--- | :--- |
| Pages/ | Contains all **Page Object classes** (ContactPage.cs, GooglePage.cs). Each class defines element locators and user action methods for a specific page. |
| Tests/ | Contains the **Test classes** (PrometheusTests.cs). These define the test scenarios using NUnit attributes and call methods from the Page Objects. |
| Utilities/ | Stores helper classes for configuration (ConfigSettings.cs) and logging (ExtentReportManager.cs). |

-----

## 📊 Reporting

The framework generates detailed HTML reports using ExtentReports:

  * Location: Reports are copied to the Reports/ folder at the project root level upon test completion.
  * Naming: Each report is automatically renamed with a timestamp (ExtentReport\_ddMMyyyy\_HHmmss.html) to ensure history is preserved.
  * Evidence: Failed assertions automatically capture and embed a screenshot into the report for failure analysis. A final screenshot is also captured for every test.