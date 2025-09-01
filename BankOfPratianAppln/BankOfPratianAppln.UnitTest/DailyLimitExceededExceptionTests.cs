using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using BankOfPratianAppln; 

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class DailyLimitExceededExceptionTests
    {
        [TestMethod]
        public void Test_DailyLimitExceededException_Constructor()
        {
            // Arrange
            string expectedMessage = "Daily limit exceeded.";

            // Act
            var exception = new DailyLimitExceededException(expectedMessage);

            // Assert
            Assert.IsNotNull(exception, "Exception instance should not be null.");
            Assert.AreEqual(expectedMessage, exception.Message, "Exception message should match the expected message.");
        }
    }
}

