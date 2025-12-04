using Microsoft.Extensions.Configuration;

namespace PrometheusAutomation.Utilities
{
    public static class ConfigSettings
    {
        private static IConfigurationRoot _config;

        static ConfigSettings()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            _config = builder.Build();
        }

        public static string Url => _config["AppSettings:Url"];
        public static string Browser => _config["AppSettings:Browser"];
        public static bool Headless => bool.Parse(_config["AppSettings:Headless"]);
        public static int SlowMo => int.Parse(_config["AppSettings:SlowMo"]);
        public static string UserAgent => _config["AppSettings:UserAgent"];
    }
}