using Microsoft.Playwright;
using NUnit.Framework;
using PrometheusAutomation.Utilities;
using System;
using System.Threading.Tasks;
using AventStack.ExtentReports;

namespace PrometheusAutomation.Tests
{
    public class BaseTest
    {
        protected IPlaywright _playwright;
        protected IBrowser _browser;
        protected IBrowserContext _context;
        protected IPage _page;
        protected ExtentTest _test;

        [SetUp]
        public async Task Setup()
        {
            _test = ExtentReportManager.CreateTest(TestContext.CurrentContext.Test.Name);

            _playwright = await Playwright.CreateAsync();
            _browser = await LaunchBrowserAsync();
            _context = await CreateBrowserContextAsync();
            _page = await _context.NewPageAsync();
        }

        private async Task<IBrowser> LaunchBrowserAsync()
        {
            string browserConfig = ConfigSettings.Browser.ToLower();

            var options = new BrowserTypeLaunchOptions
            {
                Headless = ConfigSettings.Headless,
                SlowMo = ConfigSettings.SlowMo,
                Args = new[]
                {
                    "--disable-blink-features=AutomationControlled",
                    "--disable-infobars",
                    "--window-size=1920,1080"
                },
                IgnoreDefaultArgs = new[] { "--enable-automation" }
            };

            if (browserConfig == "firefox")
            {
                return await _playwright.Firefox.LaunchAsync(options);
            }
            else if (browserConfig == "webkit")
            {
                return await _playwright.Webkit.LaunchAsync(options);
            }
            else
            {
                options.Channel = browserConfig == "chromium" ? null : browserConfig;
                return await _playwright.Chromium.LaunchAsync(options);
            }
        }

        private async Task<IBrowserContext> CreateBrowserContextAsync()
        {
            var options = new BrowserNewContextOptions
            {
                UserAgent = ConfigSettings.UserAgent,
                ViewportSize = null,
                IgnoreHTTPSErrors = true
            };

            return await _browser.NewContextAsync(options);
        }

        [TearDown]
        public async Task TearDown()
        {
            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            string screenshotBase64 = string.Empty;

            if (_page != null)
            {
                try
                {
                    var bytes = await _page.ScreenshotAsync();
                    screenshotBase64 = Convert.ToBase64String(bytes);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Error] Failed to capture final screenshot: {ex.Message}");
                }
            }

            if (outcome == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                string errorMsg = TestContext.CurrentContext.Result.Message;
                var log = _test?.Fail($"Test Failed: {errorMsg}");

                if (log != null && !string.IsNullOrEmpty(screenshotBase64))
                {
                    log.AddScreenCaptureFromBase64String(screenshotBase64, "Teardown Screenshot");
                }
            }
            else if (outcome == NUnit.Framework.Interfaces.TestStatus.Passed)
            {
                var log = _test?.Pass("Test Completed Successfully");

                if (log != null && !string.IsNullOrEmpty(screenshotBase64))
                {
                    log.AddScreenCaptureFromBase64String(screenshotBase64, "Final Screenshot");
                }
            }

            if (_context != null) await _context.CloseAsync();
            if (_browser != null) await _browser.CloseAsync();
        }
    }
}