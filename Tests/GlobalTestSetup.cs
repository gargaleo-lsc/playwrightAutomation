using NUnit.Framework;
using PrometheusAutomation.Utilities;

namespace PrometheusAutomation.Tests
{
    [SetUpFixture]
    public class GlobalTestSetup
    {
        [OneTimeSetUp]
        public void RunBeforeAnyTests()
        {
            // Initializes the report once for the entire test run
            ExtentReportManager.GetInstance();
        }

        [OneTimeTearDown]
        public void RunAfterAllTests()
        {
            // Flush and Copy the report only after ALL tests are done
            ExtentReportManager.FlushAndCopyReport();
        }
    }
}