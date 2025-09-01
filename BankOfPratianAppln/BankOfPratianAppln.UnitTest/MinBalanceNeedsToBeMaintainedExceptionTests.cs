using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class MinBalanceNeedsToBeMaintainedExceptionTests
    {
        [TestMethod]
        public void Test_Constructor_WithMessage()
        {
            // Arrange
            string expectedMessage = "Minimum balance requirement not met.";

            // Act
            var exception = new MinBalanceNeedsToBeMaintainedException(expectedMessage);

            // Assert
            Assert.AreEqual(expectedMessage, exception.Message, "Exception message is not set correctly.");
        }

        [TestMethod]
        public void Test_Constructor_WithEmptyMessage()
        {
            // Act
            var exception = new MinBalanceNeedsToBeMaintainedException(string.Empty);

            // Assert
            Assert.AreEqual(string.Empty, exception.Message, "Exception message should be empty.");
        }

        [TestMethod]
        public void Test_Constructor_WithNullMessage()
        {
            // Act
            var exception = new MinBalanceNeedsToBeMaintainedException(null);

            // Assert
            Assert.AreEqual(null, exception.Message, "Exception message should be null.");
        }
    }
}

