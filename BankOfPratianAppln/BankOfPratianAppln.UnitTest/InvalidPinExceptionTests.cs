using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class InvalidPinExceptionTests
    {
        [TestMethod]
        public void Test_InvalidPinException_Constructor()
        {
            // Arrange
            string expectedMessage = "Invalid PIN provided.";

            // Act
            var exception = new InvalidPinException(expectedMessage);

            // Assert
            Assert.IsNotNull(exception, "Exception should not be null.");
            Assert.AreEqual(expectedMessage, exception.Message, "Exception message does not match.");
        }

        [TestMethod]
        public void Test_InvalidPinException_InheritsFromApplicationException()
        {
            // Arrange
            var exception = new InvalidPinException("Test message");

            // Act & Assert
            Assert.IsInstanceOfType(exception, typeof(ApplicationException), "Exception does not inherit from ApplicationException.");
        }
    }
}

