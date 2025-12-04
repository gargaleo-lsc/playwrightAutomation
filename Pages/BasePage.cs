using Microsoft.Playwright;
using NUnit.Framework;
using PrometheusAutomation.Utilities;
using System;
using System.Threading.Tasks;
using AventStack.ExtentReports;

namespace PrometheusAutomation.Pages
{
    public class BasePage
    {
        protected readonly IPage _page;
        protected readonly ExtentTest _test;

        public BasePage(IPage page, ExtentTest test)
        {
            _page = page;
            _test = test;
        }

        public async Task ClickElementAsync(ILocator locator, string elementName)
        {
            try
            {
                await locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
                await locator.ClickAsync();
                await LogInfo($"Clicked on: {elementName}");
            }
            catch (Exception ex)
            {
                await LogError($"Failed to click on {elementName}. Error: {ex.Message}");
                throw;
            }
        }

        public async Task TypeTextAsync(ILocator locator, string text, string elementName)
        {
            try
            {
                await locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
                await locator.FillAsync(text);
                await LogInfo($"Typed '{text}' into {elementName}");
            }
            catch (Exception ex)
            {
                await LogError($"Failed to type into {elementName}. Error: {ex.Message}");
                throw;
            }
        }

        public async Task AssertTrueAsync(bool condition, string message)
        {
            if (condition)
            {
                await LogPass(message);
            }
            else
            {
                await LogFail($"Assertion Failed: {message}");
                Assert.That(condition, Is.True, message);
            }
        }

        public async Task HandleHelpPopupsAsync()
        {
            try
            {
                var closeSelectors = new[]
                {
                    "#interactive-close-button",
                    ".leadin-modal-close",
                    "button[aria-label='Close']",
                    ".modal-close",
                    "div[class*='close']",
                    "#hs-eu-decline-button"
                };

                foreach (var selector in closeSelectors)
                {
                    var closeBtn = _page.Locator(selector);
                    if (await closeBtn.First.IsVisibleAsync(new LocatorIsVisibleOptions { Timeout = 500 }))
                    {
                        await closeBtn.First.ClickAsync();
                        await LogInfo($"Closed popup using selector: {selector}");
                        await _page.WaitForTimeoutAsync(500);
                        return;
                    }
                }

                foreach (var frame in _page.Frames)
                {
                    var frameCloseBtn = frame.Locator("#interactive-close-button");
                    if (await frameCloseBtn.IsVisibleAsync(new LocatorIsVisibleOptions { Timeout = 100 }))
                    {
                        await frameCloseBtn.ClickAsync();
                        await LogInfo("Closed popup found inside an iframe");
                        await _page.WaitForTimeoutAsync(500);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Info] Popup check skipped or failed: {ex.Message}");
            }
        }

        public async Task LogInfo(string message)
        {
            Console.WriteLine($"[INFO] {message}");
            _test?.Info(message);
            await Task.CompletedTask;
        }

        public async Task LogPass(string message)
        {
            Console.WriteLine($"[PASS] {message}");
            _test?.Pass(message);
            await Task.CompletedTask;
        }

        public async Task LogFail(string message)
        {
            Console.WriteLine($"[FAIL] {message}");
            string screenshot = await CaptureScreenshotAsync();

            if (_test != null)
            {
                _test.Fail(message);
                if (!string.IsNullOrEmpty(screenshot))
                {
                    _test.AddScreenCaptureFromBase64String(screenshot, "Failure Screenshot");
                }
            }
            await Task.CompletedTask;
        }

        public async Task LogError(string message)
        {
            Console.WriteLine($"[ERROR] {message}");
            string screenshot = await CaptureScreenshotAsync();

            if (_test != null)
            {
                _test.Fail(message);
                if (!string.IsNullOrEmpty(screenshot))
                {
                    _test.AddScreenCaptureFromBase64String(screenshot, "Error Screenshot");
                }
            }
            await Task.CompletedTask;
        }

        private async Task<string> CaptureScreenshotAsync()
        {
            try
            {
                if (_page != null && !_page.IsClosed)
                {
                    var bytes = await _page.ScreenshotAsync(new PageScreenshotOptions
                    {
                        FullPage = true,
                        Timeout = 5000
                    });
                    return Convert.ToBase64String(bytes);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARN] Screenshot capture failed: {ex.Message}");
            }
            return string.Empty;
        }
    }
}