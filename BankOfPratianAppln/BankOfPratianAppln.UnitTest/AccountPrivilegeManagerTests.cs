using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using BankOfPratianAppln;  // Ensure this namespace is included

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class AccountPrivilegeManagerTests
    {
        [TestMethod]
        public void Test_GetDailyLimit_ValidPrivilegeType()
        {
            // Arrange
            PrivilegeType regular = PrivilegeType.REGULAR;
            PrivilegeType gold = PrivilegeType.GOLD;
            PrivilegeType premium = PrivilegeType.PREMIUM;

            // Act
            double regularLimit = AccountPrivilegeManager.GetDailyLimit(regular);
            double goldLimit = AccountPrivilegeManager.GetDailyLimit(gold);
            double premiumLimit = AccountPrivilegeManager.GetDailyLimit(premium);

            // Assert
            Assert.AreEqual(100000.0, regularLimit, "Regular privilege limit is incorrect.");
            Assert.AreEqual(200000.0, goldLimit, "Gold privilege limit is incorrect.");
            Assert.AreEqual(300000.0, premiumLimit, "Premium privilege limit is incorrect.");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidPrivilegeTypeException))]
        public void Test_GetDailyLimit_InvalidPrivilegeType_ThrowsInvalidPrivilegeTypeException()
        {
            // Arrange
            PrivilegeType invalidPrivilegeType = (PrivilegeType)999; // Assuming 999 is not a valid value

            // Act
            AccountPrivilegeManager.GetDailyLimit(invalidPrivilegeType);

            // Assert is handled by ExpectedException
        }
    }
}

