using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankOfPratianAppln;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class AccountDoesNotExistExceptionTests
    {
        [TestMethod]
        public void Test_Exception_Message()
        {
            // Arrange
            string expectedMessage = "Account does not exist.";

            // Act
            var exception = new AccountDoesNotExistException(expectedMessage);

            // Assert
            Assert.AreEqual(expectedMessage, exception.Message);
        }
    }
}
