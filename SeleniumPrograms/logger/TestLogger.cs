using log4net;
using log4net.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.IO;

namespace SeleniumPrograms.logger
{
    internal class TestLogger
    {
        public static readonly ILog log = LogManager.GetLogger(typeof(TestLogger));

        static void Main(string[] args)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            // Start from baseDir
            string projectPath = baseDir;

            // Move up until .csproj is found
            while (!File.Exists(Path.Combine(projectPath, "SeleniumPrograms.csproj")))
            {
                projectPath = Directory.GetParent(projectPath).FullName;
            }

            // Now this is guaranteed project root
            string logDir = Path.Combine(projectPath, "logs");
            Directory.CreateDirectory(logDir);

            // Set log file path dynamically
            string logFilePath = Path.Combine(logDir, "app.log");
            GlobalContext.Properties["LogFileName"] = logFilePath;

            // Config path (from resources folder)
            string configPath = Path.Combine(baseDir, "resources", "log4net.config");

            Console.WriteLine("Config Path: " + configPath);
            Console.WriteLine("Exists: " + File.Exists(configPath));
            Console.WriteLine("Log File Path: " + logFilePath);

            // Initialize log4net
            XmlConfigurator.Configure(new FileInfo(configPath));

            log.Info("Logger started...");

            IWebDriver driver = new ChromeDriver();
            log.Info("Browser launched");

            driver.Navigate().GoToUrl("https://driveplayer.online");
            log.Info("Navigated to the url");

            driver.Quit();
            log.Info("Browser closed");
        }
    }
}