using Microsoft.Playwright;
using System.Threading.Tasks;
using AventStack.ExtentReports;

namespace PrometheusAutomation.Pages
{
    public class GooglePage : BasePage
    {
        private ILocator SearchBox => _page.GetByLabel("Search", new() { Exact = true }).Or(_page.Locator("textarea[name='q']"));
        private ILocator SearchResults => _page.Locator("#search, #rso");

        public GooglePage(IPage page, ExtentTest test) : base(page, test) { }

        public async Task NavigateToAsync(string url)
        {
            await _page.GotoAsync(url);
            await LogInfo($"Navigated to: {url}");
            await HandleGoogleConsentAsync();
        }

        public async Task PerformSearchAsync(string query)
        {
            await TypeTextAsync(SearchBox, query, "Google Search Box");

            await SearchBox.PressAsync("Enter");
            await LogInfo("Pressed Enter on SearchBox to search");

            try
            {
                await SearchResults.First.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 10000 });
            }
            catch
            {
                await LogInfo("Warning: Search results took longer than 10s to appear.");
            }
        }

        public async Task VerifySearchResultContainsAsync(string expectedText)
        {
            var resultsText = await SearchResults.First.InnerTextAsync();
            await AssertTrueAsync(resultsText.Contains(expectedText), $"Search results should contain '{expectedText}'");
        }

        public async Task ClickContactUsLinkAsync()
        {
            var contactLink = _page.GetByRole(AriaRole.Link, new() { Name = "Contact Us", Exact = false }).First;

            if (await contactLink.IsVisibleAsync())
            {
                await ClickElementAsync(contactLink, "Search Result: Contact Us Link");
            }
            else
            {
                await LogInfo("'Contact Us' specific link not found. Trying main result.");
                var mainLink = _page.GetByRole(AriaRole.Link, new() { Name = "Prometheus Group", Exact = false }).First;
                await ClickElementAsync(mainLink, "Search Result: Main Link (Fallback)");
            }

            await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        }

        private async Task HandleGoogleConsentAsync()
        {
            var acceptButton = _page.Locator("#L2AGLb, button:has-text('Accept all'), button:has-text('I agree')").First;

            if (await acceptButton.IsVisibleAsync(new LocatorIsVisibleOptions { Timeout = 3000 }))
            {
                await acceptButton.ClickAsync();
                await LogInfo("Handled Google Cookie Consent Banner");
            }
        }
    }
}