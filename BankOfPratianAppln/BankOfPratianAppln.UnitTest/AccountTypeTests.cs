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
    public class AccountTypeTests
    {
        [TestMethod]
        public void Test_AccountType_Values()
        {
            // Arrange
            var expectedSavings = 0;
            var expectedCurrent = 1;

            // Act
            var savingsValue = (int)AccountType.SAVINGS;
            var currentValue = (int)AccountType.CURRENT;

            // Assert
            Assert.AreEqual(expectedSavings, savingsValue, "Savings account type value is incorrect.");
            Assert.AreEqual(expectedCurrent, currentValue, "Current account type value is incorrect.");
        }
    }
}

