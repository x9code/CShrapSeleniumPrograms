using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPrograms.CDP
{
    internal class NewTab
    {
        public static void Main(string[] args)
        {
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            driver.Url = "https://driveplayer.online/?autolock=false";
            driver.SwitchTo().NewWindow(WindowType.Tab);
            driver.Url = "https://driveplayer.online";

        }
    }
}
