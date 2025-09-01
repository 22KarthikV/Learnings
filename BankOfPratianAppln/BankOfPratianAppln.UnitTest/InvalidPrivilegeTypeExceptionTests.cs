using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class InvalidPrivilegeTypeExceptionTests
    {
        [TestMethod]
        public void Test_InvalidPrivilegeTypeException_Constructor()
        {
            // Arrange
            string expectedMessage = "Invalid privilege type encountered.";

            // Act
            var exception = new InvalidPrivilegeTypeException(expectedMessage);

            // Assert
            Assert.IsNotNull(exception, "Exception should not be null.");
            Assert.AreEqual(expectedMessage, exception.Message, "Exception message does not match.");
        }

        [TestMethod]
        public void Test_InvalidPrivilegeTypeException_InheritsFromApplicationException()
        {
            // Arrange
            var exception = new InvalidPrivilegeTypeException("Test message");

            // Act & Assert
            Assert.IsInstanceOfType(exception, typeof(ApplicationException), "Exception does not inherit from ApplicationException.");
        }
    }
}

