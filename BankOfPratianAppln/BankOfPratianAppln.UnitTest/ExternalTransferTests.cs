using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BankOfPratianAppln;
using System;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class ExternalTransferTests
    {
        [TestMethod]
        public void Test_ExternalTransfer_Properties()
        {
            // Arrange
            var externalAccount = new ExternalAccount
            {
                AccNo = "987654321",
                BankCode = "CITI",
                BankName = "CITI Bank"
            };

            var externalTransfer = new ExternalTransfer
            {
                ToExternalAccount = externalAccount,
                FromAccPin = "1234",
                TransID = 1,  // Ensure this is an int if TransID is defined as int
                FromAccountNo = "ACC001",
                TransDate = DateTime.Now,
                Amount = 500.00,
                Status = TransactionStatus.OPEN
            };

            // Act
            var toExternalAccount = externalTransfer.ToExternalAccount;
            var fromAccPin = externalTransfer.FromAccPin;
            var transID = externalTransfer.TransID;
            var fromAccountNo = externalTransfer.FromAccountNo;
            var transDate = externalTransfer.TransDate;
            var amount = externalTransfer.Amount;
            var status = externalTransfer.Status;

            // Assert
            Assert.AreEqual("987654321", toExternalAccount.AccNo, "The account number of the external account should match.");
            Assert.AreEqual("CITI", toExternalAccount.BankCode, "The bank code should match.");
            Assert.AreEqual("CITI Bank", toExternalAccount.BankName, "The bank name should match.");
            Assert.AreEqual("1234", fromAccPin, "The PIN should match.");
            Assert.AreEqual(1, transID, "The transaction ID should match.");
            Assert.AreEqual("ACC001", fromAccountNo, "The from account number should match.");
            Assert.AreEqual(TransactionStatus.OPEN, status, "The transaction status should match.");
            Assert.AreEqual(500.00, amount, "The transaction amount should match.");
        }
    }
}
