using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace SeleniumPrograms.utility
{
    internal class ReadingXml
    {
        static void Main(string[] args)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "resources", "data.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            string username = doc.SelectSingleNode("//username").InnerText;
            string password = doc.SelectSingleNode("//password").InnerText;
            string url = doc.SelectSingleNode("//url").InnerText;

            Console.WriteLine(username);
            Console.WriteLine(password);
            Console.WriteLine(url);
        }
    }
}
