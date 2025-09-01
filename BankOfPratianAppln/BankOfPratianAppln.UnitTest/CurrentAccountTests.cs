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
    public class CurrentAccountTests
    {
        private CurrentAccount _currentAccount;

        [TestInitialize]
        public void Setup()
        {
            // Mock IDGenerator if needed or use a fixed ID generator for predictable results
            _currentAccount = new CurrentAccount();
        }

        [TestMethod]
        public void Test_CurrentAccount_Constructor()
        {
            // Arrange
            string prefix = "CUR";

            // Act
            string accNo = _currentAccount.AccNo;

            // Assert
            Assert.IsTrue(accNo.StartsWith(prefix), "Account number should start with 'CUR'.");
            Assert.IsTrue(accNo.Length > prefix.Length, "Account number should be longer than the prefix.");
        }

        [TestMethod]
        public void Test_GetAccType()
        {
            // Act
            string accType = _currentAccount.GetAccType();

            // Assert
            Assert.AreEqual("Current", accType, "GetAccType should return 'Current'.");
        }

        [TestMethod]
        public void Test_OpenAccount()
        {
            // Act
            bool result = _currentAccount.Open();

            // Assert
            Assert.IsTrue(result, "Open method should return true.");
            Assert.IsTrue(_currentAccount.Active, "Account should be active after opening.");
            Assert.AreEqual(DateTime.Now.Date, _currentAccount.DateOfOpening.Date, "Date of opening should be today's date.");
        }

        [TestMethod]
        public void Test_CloseAccount()
        {
            // Arrange
            _currentAccount.Open(); // Ensure account is opened first

            // Act
            bool result = _currentAccount.Close();

            // Assert
            Assert.IsTrue(result, "Close method should return true.");
            Assert.IsFalse(_currentAccount.Active, "Account should be inactive after closing.");
            Assert.AreEqual(0, _currentAccount.Balance, "Account balance should be zero after closing.");
        }
    }
}
