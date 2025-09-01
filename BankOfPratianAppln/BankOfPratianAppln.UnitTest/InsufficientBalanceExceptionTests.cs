using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class InsufficientBalanceExceptionTests
    {
        [TestMethod]
        public void Test_InsufficientBalanceException_Constructor()
        {
            // Arrange
            string expectedMessage = "Insufficient balance for the transaction.";

            // Act
            var exception = new InsufficientBalanceException(expectedMessage);

            // Assert
            Assert.IsNotNull(exception, "Exception should not be null.");
            Assert.AreEqual(expectedMessage, exception.Message, "Exception message does not match.");
        }

        [TestMethod]
        public void Test_InsufficientBalanceException_InheritsFromApplicationException()
        {
            // Arrange
            var exception = new InsufficientBalanceException("Test message");

            // Act & Assert
            Assert.IsInstanceOfType(exception, typeof(ApplicationException), "Exception does not inherit from ApplicationException.");
        }
    }
}

