using NUnit.Framework;
using PrometheusAutomation.Pages;
using PrometheusAutomation.Utilities;
using System.Threading.Tasks;
using AventStack.ExtentReports;

namespace PrometheusAutomation.Tests
{
    [TestFixture]
    public class PrometheusTests : BaseTest
    {
        [Test]
        public async Task VerifyContactUsRequiredFields()
        {
            var googlePage = new GooglePage(_page, _test);
            var contactPage = new ContactPage(_page, _test);

            await googlePage.NavigateToAsync(ConfigSettings.Url);

            await googlePage.PerformSearchAsync("Prometheus Group Contact Us");

            await googlePage.VerifySearchResultContainsAsync("Prometheus Group");

            await googlePage.ClickContactUsLinkAsync();

            await _page.WaitForURLAsync("**/contact*", new Microsoft.Playwright.PageWaitForURLOptions { Timeout = 10000 });

            await contactPage.AssertTrueAsync(_page.Url.Contains("contact"), "Verified URL contains 'contact'");

            await contactPage.FillContactFormPartialAsync("John", "Doe");

            await contactPage.SubmitFormAsync();

            await contactPage.ValidateAdditionalRequiredFieldsAsync(4);
        }
    }
}