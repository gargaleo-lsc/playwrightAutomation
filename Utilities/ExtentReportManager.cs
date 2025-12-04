using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using System;
using System.IO;
using System.Threading;

namespace PrometheusAutomation.Utilities
{
    public class ExtentReportManager
    {
        private static ExtentReports _extent;

        private static AsyncLocal<ExtentTest> _test = new AsyncLocal<ExtentTest>();

        public static readonly string ReportFileName = "ExtentReport.html";
        public static readonly string ReportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", ReportFileName);

        public static ExtentReports GetInstance()
        {
            if (_extent == null)
            {
                var dir = Path.GetDirectoryName(ReportPath);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                var htmlReporter = new ExtentSparkReporter(ReportPath);
                htmlReporter.Config.Theme = Theme.Dark;
                htmlReporter.Config.DocumentTitle = "Prometheus Automation Report";
                htmlReporter.Config.ReportName = "Automation Test Results";

                _extent = new ExtentReports();
                _extent.AttachReporter(htmlReporter);
                _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
                _extent.AddSystemInfo("Browser", ConfigSettings.Browser);
                _extent.AddSystemInfo("Environment", "QA");
            }
            return _extent;
        }

        public static ExtentTest GetTest()
        {
            return _test.Value;
        }

        public static ExtentTest CreateTest(string testName)
        {
            var test = GetInstance().CreateTest(testName);
            _test.Value = test;
            return test;
        }

        public static void FlushAndCopyReport()
        {
            if (_extent != null)
            {
                _extent.Flush();
            }

            try
            {
                string workingDir = AppDomain.CurrentDomain.BaseDirectory;
                string projectDir = FindProjectRoot(workingDir);

                if (string.IsNullOrEmpty(projectDir))
                {
                    Console.WriteLine("[Report] Warning: Could not locate project root. Report remains in bin folder.");
                    return;
                }

                string timestamp = DateTime.Now.ToString("ddMMyyyy_HHmmss");
                string timestampedFileName = $"ExtentReport_{timestamp}.html";

                string destDir = Path.Combine(projectDir, "Reports");
                string destFile = Path.Combine(destDir, timestampedFileName);

                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                Thread.Sleep(500);

                if (File.Exists(ReportPath))
                {
                    File.Copy(ReportPath, destFile, true);
                    Console.WriteLine($"[Report] Report copied to project folder: {destFile}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Report] Error copying report: {ex.Message}");
            }
        }

        private static string FindProjectRoot(string startPath)
        {
            DirectoryInfo dir = new DirectoryInfo(startPath);
            while (dir != null)
            {
                if (dir.GetFiles("*.csproj").Length > 0)
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            return null;
        }
    }
}