using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPrograms.NUnitLearning
{
    internal class TestCase1
    {
        [Test, Order(2)]
        public void LoginTest()
        {
            Console.WriteLine("Logging into the application..");
        }
        [Test, Order(1)]
        public void RegUser()
        {
            Console.WriteLine("User Registration");
        }

    }
}
