using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

class Synchronization
{
    static void Main(string[] args)
    {
        IWebDriver driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        driver.Url = "https://driveplayer.online";
        //driver.FindElement(By.XPath("//input[@type='password']")).SendKeys("9090");
        //driver.FindElement(By.XPath("//button[@type='submit']")).Click();
        driver.FindElement(By.XPath("//button[contains(.,'Forgot PIN?')]")).Click();
        driver.FindElement(By.XPath("//button[contains(.,'Send OTP')]")).Click();
        Thread.Sleep(12000);
        driver.FindElement(By.XPath("//button[text()='Set New PIN & Unlock']")).Click();
        IWait<IWebDriver> wait = new DefaultWait<IWebDriver>(driver)
        {
            Timeout = TimeSpan.FromSeconds(30),
            PollingInterval = TimeSpan.FromSeconds(5)
        };
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        driver.FindElement(By.XPath("//input[@placeholder='Search...']")).SendKeys("Born to die");
        driver.FindElement(By.XPath("//*[@id=\"root\"]/div/main/div/div[3]/div[2]/div[1]/div[2]/div/h4")).Click();
       // WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[@id=\"root\"]/div/div[4]/div[2]/div[1]/div[2]/div/h3"))).Click();
        Thread.Sleep(12000);
        driver.Quit();
    }
}
