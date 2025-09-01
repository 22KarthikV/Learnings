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
    public class AccountFactoryTests
    {
        [TestMethod]
        public void Test_CreateSavingsAccount()
        {
            // Arrange
            AccountType accountType = AccountType.SAVINGS;

            // Act
            IAccount account = AccountFactory.CreateAccount(accountType);

            // Assert
            Assert.IsNotNull(account);
            Assert.IsInstanceOfType(account, typeof(SavingsAccount));
        }

        [TestMethod]
        public void Test_CreateCurrentAccount()
        {
            // Arrange
            AccountType accountType = AccountType.CURRENT;

            // Act
            IAccount account = AccountFactory.CreateAccount(accountType);

            // Assert
            Assert.IsNotNull(account);
            Assert.IsInstanceOfType(account, typeof(CurrentAccount));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test_CreateAccount_InvalidType_ThrowsArgumentException()
        {
            // Arrange
            AccountType invalidAccountType = (AccountType)999; // Assuming 999 is not a valid AccountType

            // Act
            AccountFactory.CreateAccount(invalidAccountType);

            // Assert is handled by ExpectedException
        }
    }
}

