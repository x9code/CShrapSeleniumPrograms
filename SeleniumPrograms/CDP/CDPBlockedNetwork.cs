using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPrograms.CDP
{
    internal class CDPBlockedNetwork
    {
        public static void Main(string[] agrs)
        {
            IWebDriver driver = new ChromeDriver();
            DevToolsSession session = ((IDevTools)driver).GetDevToolsSession();
            var domain = session.GetVersionSpecificDomains<OpenQA.Selenium.DevTools.V144.DevToolsSessionDomains>();
            domain.Network.Enable(new OpenQA.Selenium.DevTools.V144.Network.EnableCommandSettings());
            domain.Network.SetBlockedURLs(new OpenQA.Selenium.DevTools.V144.Network.SetBlockedURLsCommandSettings()
            {
                Urls = new string[] {".jpeg",".jpg",".webp",".png",".gif"}

            });
            driver.Manage().Window.Maximize();
            driver.Url = "https://www.makemytrip.com/";
        }

    }
}
