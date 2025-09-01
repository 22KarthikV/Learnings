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
    public class ExternalAccountTests
    {
        [TestMethod]
        public void Test_ExternalAccount_Properties()
        {
            // Arrange
            var externalAccount = new ExternalAccount
            {
                AccNo = "123456789",
                BankCode = "CITI",
                BankName = "CITI Bank"
            };

            // Act
            string accNo = externalAccount.AccNo;
            string bankCode = externalAccount.BankCode;
            string bankName = externalAccount.BankName;

            // Assert
            Assert.AreEqual("123456789", accNo, "Account number should match the expected value.");
            Assert.AreEqual("CITI", bankCode, "Bank code should match the expected value.");
            Assert.AreEqual("CITI Bank", bankName, "Bank name should match the expected value.");
        }
    }
}

