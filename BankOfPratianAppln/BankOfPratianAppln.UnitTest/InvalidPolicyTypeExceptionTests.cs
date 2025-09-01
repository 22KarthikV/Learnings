using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class InvalidPolicyTypeExceptionTests
    {
        [TestMethod]
        public void Test_InvalidPolicyTypeException_Constructor()
        {
            // Arrange
            string expectedMessage = "Invalid policy type encountered.";

            // Act
            var exception = new InvalidPolicyTypeException(expectedMessage);

            // Assert
            Assert.IsNotNull(exception, "Exception should not be null.");
            Assert.AreEqual(expectedMessage, exception.Message, "Exception message does not match.");
        }

        [TestMethod]
        public void Test_InvalidPolicyTypeException_InheritsFromApplicationException()
        {
            // Arrange
            var exception = new InvalidPolicyTypeException("Test message");

            // Act & Assert
            Assert.IsInstanceOfType(exception, typeof(ApplicationException), "Exception does not inherit from ApplicationException.");
        }
    }
}

