using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SeleniumPrograms.utility
{
    internal class ReadingXDocument
    {
        static void Main(string[] args)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "resources", "data.xml");
            XDocument doc = XDocument.Load(path);

            // Read values
            string username = doc.Descendants("username").First().Value;
            string password = doc.Descendants("password").First().Value;
            string url = doc.Descendants("url").First().Value;

            Console.WriteLine(username);
            Console.WriteLine(password);
            Console.WriteLine(url);
        }
    }
}
