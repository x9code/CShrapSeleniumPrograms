using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPrograms.CDP
{
    internal class RelativeLocators
    {
        public static void Main(string[] args)
        {
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            driver.Url = "https://demoapps.qspiders.com/ui/formValidation?sublist=0";
            Thread.Sleep(5000);
            IWebElement below = driver.FindElement(RelativeBy.WithLocator(By.Id("fullName")).Below(By.XPath("//label[text()='Full Name']")));
            below.SendKeys("Deepak");
        }   
        
    }
}
