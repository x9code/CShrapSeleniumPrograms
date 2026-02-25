using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPrograms.testcases
{
    internal class ScreenShots
    {
        static void Main(string[] args)
        {
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            driver.Url = "http://localhost:5173/?autolock=false";
            Thread.Sleep(5000);
            Screenshot sc = driver.TakeScreenshot();
            sc.SaveAsFile("C:\\Users\\Admin\\source\\repos\\SeleniumPrograms\\SeleniumPrograms\\screenshot\\image1.png");
            driver.Quit();
        }
    }
}
