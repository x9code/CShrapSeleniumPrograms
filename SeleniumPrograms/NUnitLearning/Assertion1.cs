using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPrograms.NUnitLearning
{
    internal class Assertion1
    {
        [Test]
        public void TitleVerification()
        {
            string expectedTitle = "google";
            string actualTitle = "google";
            Assert.That(expectedTitle, Is.EqualTo(actualTitle), "Title is not matching");
        }
    }
}
