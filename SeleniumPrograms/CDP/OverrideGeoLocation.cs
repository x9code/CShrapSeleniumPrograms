using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPrograms.CDP
{
    internal class OverrideGeoLocation
    {
        public static void Main(string[] agrs)
        {
            IWebDriver driver = new ChromeDriver();
            DevToolsSession session = ((IDevTools)driver).GetDevToolsSession();
            var domain = session.GetVersionSpecificDomains<OpenQA.Selenium.DevTools.V144.DevToolsSessionDomains>();
            domain.Emulation.SetGeolocationOverride(new OpenQA.Selenium.DevTools.V144.Emulation.SetGeolocationOverrideCommandSettings() {
                Latitude = 51.509865,
                Longitude = -0.118092,
                Accuracy = 100
            });
            driver.Url = "https://www.gps-coordinates.net/my-location";

        }
    }
}
