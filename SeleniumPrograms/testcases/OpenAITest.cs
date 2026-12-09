using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumPrograms.testcases
{
    internal class OpenAITest
    {
        public static async Task<string> GetAIEnhancedXPath(string elementDescription)
        {
            string apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Set the GEMINI_API_KEY environment variable before running this demo.");

            using (HttpClient client = new HttpClient())
            {
                string prompt = $"Generate a reliable XPath for this element: {elementDescription}. Only return XPath.";

                var json = new JObject
                {
                    ["contents"] = new JArray
                    {
                        new JObject
                        {
                            ["role"] = "user",
                            ["parts"] = new JArray
                            {
                                new JObject
                                {
                                    ["text"] = prompt
                                }
                            }
                        }
                    }
                };

                using var request = new HttpRequestMessage(
                    HttpMethod.Post, "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent");
                request.Headers.Add("x-goog-api-key", apiKey);
                request.Content = new StringContent(json.ToString(), Encoding.UTF8, "application/json");
                using var response = await client.SendAsync(request);

                string responseData = await response.Content.ReadAsStringAsync();

                Console.WriteLine("Status: " + response.StatusCode);
                Console.WriteLine("API Response: " + responseData);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"API Error: {response.StatusCode}");
                }

                JObject parsed = JObject.Parse(responseData);

                var candidates = parsed["candidates"];
                if (candidates == null || !candidates.HasValues)
                    throw new Exception("No candidates returned from API");

                string text = candidates[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

                if (string.IsNullOrEmpty(text))
                    throw new Exception("Empty response from AI");

                // Clean formatting
                return text.Replace("```xpath", "")
                           .Replace("```", "")
                           .Trim()
                           .TrimEnd('.');
            }
        }

        public static async Task Main(string[] args)
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            IWebDriver driver = new ChromeDriver(options);

            try
            {
                driver.Navigate().GoToUrl("https://accounts.google.com/");

                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

                // ✅ Stable locator (always use first)
                wait.Until(d => d.FindElement(By.Id("identifierId"))).SendKeys("hi");

                // 🔥 AI-generated XPath
                string aiXPath = await GetAIEnhancedXPath("Learn more about using Guest mode link");

                Console.WriteLine("AI XPath: " + aiXPath);

                try
                {
                    IWebElement element = wait.Until(d => d.FindElement(By.XPath(aiXPath)));
                    element.Click();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("AI XPath failed: " + ex.Message);

                    // ✅ Fallback locator (very important)
                    IWebElement fallback = driver.FindElement(By.PartialLinkText("Guest mode"));
                    fallback.Click();
                }

                await Task.Delay(3000);
            }
            finally
            {
                driver.Quit();
            }
        }
    }
}
