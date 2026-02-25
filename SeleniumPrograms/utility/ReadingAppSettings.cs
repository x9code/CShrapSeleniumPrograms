using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPrograms.utility
{
    internal class ReadingAppSettings
    {
        static void Main(string[] args)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "resources", "app-settings.json");
            string jtext = File.ReadAllText(path);
            JObject json = JObject.Parse(jtext);

            string browser = json["AppSettings"]["browser"].ToString();
            string url = json["AppSettings"]["url"].ToString();
            int wait = int.Parse(json["AppSettings"]["implicitwait"].ToString());
            string env = json["AppSettings"]["env"].ToString();
            Console.WriteLine(browser);
            Console.WriteLine(url);
            Console.WriteLine(wait);
            Console.WriteLine(env);

        }
    }
}
