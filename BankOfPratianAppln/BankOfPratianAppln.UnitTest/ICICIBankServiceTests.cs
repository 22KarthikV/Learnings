using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO; // For StringWriter

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class ICICIBankServiceTests
    {
        private ICICIBankService _iciciBankService;

        [TestInitialize]
        public void Setup()
        {
            _iciciBankService = new ICICIBankService();
        }

        [TestMethod]
        public void Test_Deposit_ValidTransaction()
        {
            // Arrange
            string accId = "123456";
            double amt = 1000.0;

            // Act
            bool result = _iciciBankService.Deposit(accId, amt);

            // Assert
            Assert.IsTrue(result, "The Deposit method should return true for valid transactions.");
        }

        [TestMethod]
        public void Test_Deposit_ConsoleOutput()
        {
            // Arrange
            string accId = "123456";
            double amt = 1000.0;

            // Redirect console output to a StringWriter to capture it
            using (var consoleOutput = new StringWriter())
            {
                Console.SetOut(consoleOutput);

                // Act
                _iciciBankService.Deposit(accId, amt);

                // Assert
                var output = consoleOutput.ToString().Trim();
                var expectedOutput = $"Deposited {amt} to ICICI Bank account {accId}";
                Assert.AreEqual(expectedOutput, output, "Console output for Deposit method did not match.");
            }
        }
    }
}
