using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPrograms.NUnitLearning
{
    [TestFixture]
    internal class RetryTest
    {


        private int _counter = 0;

        [Test, Retry(3)]
        public void TestMethod_withRetries()
        {
            _counter++;


            if (_counter < 3)
            {
                TestContext.Progress.WriteLine($"Test Attemp {_counter}");
                Assert.Fail("Simulated failure");
            }

            //Pass on the 3rd Attempt
            Assert.Pass("Test passed on attempt #" + _counter);



        }



    }
}
