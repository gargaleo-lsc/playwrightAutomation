using Microsoft.Playwright;
using System.Threading.Tasks;
using System.Collections.Generic;
using AventStack.ExtentReports;
using System;

namespace PrometheusAutomation.Pages
{
    public class ContactPage : BasePage
    {
        private ILocator SubmitButton => _page.Locator("input[type='submit'], button[type='submit']");

        private ILocator ErrorMessages => _page.Locator(".hs-error-msgs li label, .hs-error-msg");

        private ILocator FirstNameField => _page.Locator("input[name='firstname']");
        private ILocator LastNameField => _page.Locator("input[name='lastname']");
        private ILocator EmailField => _page.Locator("input[name='email']");

        private ILocator HubSpotOverlay => _page.Locator("div[id^='hs-overlay-cta-']");

        public ContactPage(IPage page, ExtentTest test) : base(page, test) { }

        public async Task SubmitFormAsync()
        {
            await SubmitButton.ScrollIntoViewIfNeededAsync();
            await ClickElementAsync(SubmitButton, "Contact Form Submit Button");
        }

        public async Task FillContactFormPartialAsync(string firstName, string lastName)
        {
            await HandleHubSpotOverlayAsync();

            await HandleHelpPopupsAsync();

            await TypeTextAsync(FirstNameField, firstName, "First Name Field");
            await TypeTextAsync(LastNameField, lastName, "Last Name Field");
        }

        private async Task HandleHubSpotOverlayAsync()
        {
            try
            {
                if (await HubSpotOverlay.First.IsVisibleAsync() == false)
                {
                    try
                    {
                        await HubSpotOverlay.First.WaitForAsync(new LocatorWaitForOptions
                        {
                            State = WaitForSelectorState.Visible,
                            Timeout = 5000
                        });
                    }
                    catch (TimeoutException)
                    {
                        return;
                    }
                }

                await LogInfo("HubSpot Overlay detected. Attempting to close...");

                var frame = _page.FrameLocator("iframe[title='Popup CTA']").First;

                var closeBtn = frame.Locator("button.interactive-close-button, div[aria-label='Close'], button[class*='close']").First;

                if (await closeBtn.IsVisibleAsync())
                {
                    await closeBtn.ClickAsync();
                    await LogInfo("Closed HubSpot Overlay");

                    await HubSpotOverlay.First.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Hidden });
                }
            }
            catch (Exception ex)
            {
                await LogInfo($"Note: HubSpot Overlay handling skipped or failed: {ex.Message}");
            }
        }

        public async Task ValidateAdditionalRequiredFieldsAsync(int expectedCount)
        {
            await ErrorMessages.First.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 5000 });

            var errorLocators = await ErrorMessages.AllAsync();
            int actualCount = errorLocators.Count;

            foreach (var errorLocator in errorLocators)
            {
                string errorText = await errorLocator.InnerTextAsync();
                string fieldName = "Unknown Field";

                try
                {
                    ILocator fieldContainer = errorLocator.Locator("xpath=ancestor::div[contains(@class, 'hs-form-field')]").First;

                    ILocator labelLocator = fieldContainer.Locator("label").First;

                    if (await labelLocator.IsVisibleAsync())
                    {
                        fieldName = await labelLocator.InnerTextAsync();

                        fieldName = fieldName.Replace("*", "").Replace("(Required)", "").Trim();

                        if (string.IsNullOrEmpty(fieldName))
                        {
                            fieldName = await fieldContainer.Locator("input, select, textarea").First.GetAttributeAsync("placeholder") ??
                                        await fieldContainer.Locator("input, select, textarea").First.GetAttributeAsync("name") ??
                                        "Unknown Field (Empty Label)";
                        }
                    }
                }
                catch
                {
                    fieldName = "Unknown Field (Extraction Failed)";
                }

                await LogPass($"Field Validation Verified: Found error '{errorText}' for field '{fieldName.ToUpper()}'");
            }

            await AssertTrueAsync(actualCount >= expectedCount,
                $"Expected at least {expectedCount} validation errors, but found {actualCount}.");
        }
    }
}