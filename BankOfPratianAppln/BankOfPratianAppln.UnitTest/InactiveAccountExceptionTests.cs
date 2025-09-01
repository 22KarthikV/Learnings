using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class InactiveAccountExceptionTests
    {
        [TestMethod]
        public void Test_InactiveAccountException_Constructor()
        {
            // Arrange
            string expectedMessage = "This account is inactive.";

            // Act
            var exception = new InactiveAccountException(expectedMessage);

            // Assert
            Assert.IsNotNull(exception, "Exception should not be null.");
            Assert.AreEqual(expectedMessage, exception.Message, "Exception message does not match.");
        }

        [TestMethod]
        public void Test_InactiveAccountException_InheritsFromApplicationException()
        {
            // Arrange
            var exception = new InactiveAccountException("Test message");

            // Act & Assert
            Assert.IsInstanceOfType(exception, typeof(ApplicationException), "Exception does not inherit from ApplicationException.");
        }
    }
}

