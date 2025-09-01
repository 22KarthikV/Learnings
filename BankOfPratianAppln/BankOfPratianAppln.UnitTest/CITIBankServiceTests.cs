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
    public class CITIBankServiceTests
    {
        private CITIBankService _citiBankService;

        [TestInitialize]
        public void Setup()
        {
            _citiBankService = new CITIBankService();
        }

        [TestMethod]
        public void Test_Deposit_ValidAmount()
        {
            // Arrange
            string accountId = "123456789";
            double amount = 1000.0;

            // Act
            bool result = _citiBankService.Deposit(accountId, amount);

            // Assert
            Assert.IsTrue(result, "Deposit should return true for valid inputs.");
            // Optionally, you can use a mock framework to verify the console output if needed
        }

        [TestMethod]
        public void Test_Deposit_ZeroAmount()
        {
            // Arrange
            string accountId = "123456789";
            double amount = 0.0;

            // Act
            bool result = _citiBankService.Deposit(accountId, amount);

            // Assert
            Assert.IsTrue(result, "Deposit should return true even for zero amount.");
            // Optionally, you can use a mock framework to verify the console output if needed
        }

        [TestMethod]
        public void Test_Deposit_NegativeAmount()
        {
            // Arrange
            string accountId = "123456789";
            double amount = -500.0;

            // Act
            bool result = _citiBankService.Deposit(accountId, amount);

            // Assert
            Assert.IsTrue(result, "Deposit should return true even for negative amount as it's simulated.");
            // Optionally, you can use a mock framework to verify the console output if needed
        }
    }
}

