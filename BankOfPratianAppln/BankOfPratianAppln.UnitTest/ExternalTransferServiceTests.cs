using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankOfPratianAppln;

namespace BankOfPratianAppln.Tests
{
    [TestClass]
    public class ExternalTransferServiceTests
    {
        private Mock<AccountManager> mockAccountManager;
        private Mock<IExternalBankService> mockBankService;
        private ExternalTransferService externalTransferService;

        [TestInitialize]
        public void SetUp()
        {
            // Initialize mocks
            mockAccountManager = new Mock<AccountManager>();
            mockBankService = new Mock<IExternalBankService>();

            // Create instance of ExternalTransferService
            externalTransferService = new ExternalTransferService(mockAccountManager.Object);

            // Setup mock behaviors
            mockAccountManager.Setup(am => am.GetBalance(It.IsAny<string>(), It.IsAny<string>())).Returns(1000.0);
            mockAccountManager.Setup(am => am.ExternalTransfer(It.IsAny<ExternalTransfer>())).Returns(true);

            // Set up a mock for the ExternalBankService
            mockBankService.Setup(bs => bs.Deposit(It.IsAny<string>(), It.IsAny<double>())).Returns(true);

            // Mock to return specific account balances for transfer tests
            mockAccountManager.Setup(am => am.Deposit(It.IsAny<string>(), It.IsAny<double>())).Returns(true);
        }

        [TestMethod]
        public void ProcessPendingTransfers_ShouldCompleteSuccessfully_WhenTransferIsValid()
        {
            // Arrange
            var externalTransfer = new ExternalTransfer
            {
                TransID = 1,
                FromAccountNo = "ACC123",
                Amount = 500.0,
                ToExternalAccount = new ExternalAccount
                {
                    AccNo = "EXT456",
                    BankCode = "CITI",
                    BankName = "CITI Bank"
                },
                FromAccPin = "1234",
                Status = TransactionStatus.OPEN
            };

            // Mock the transaction log
            TransactionLog.LogTransaction("ACC123", TransactionType.EXTERNALTRANSFER, externalTransfer);

            // Act
            externalTransferService.ProcessPendingTransfers();

            // Assert
            // Verify that the deposit method was called with correct parameters
            mockBankService.Verify(bs => bs.Deposit("EXT456", 500.0), Times.Once);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ProcessPendingTransfers_ShouldThrowException_WhenBankServiceIsUnsupported()
        {
            // Arrange
            var externalTransfer = new ExternalTransfer
            {
                TransID = 2,
                FromAccountNo = "ACC123",
                Amount = 500.0,
                ToExternalAccount = new ExternalAccount
                {
                    AccNo = "EXT789",
                    BankCode = "UNKNOWN", // Unsupported bank code
                    BankName = "Unknown Bank"
                },
                FromAccPin = "1234",
                Status = TransactionStatus.OPEN
            };

            // Mock the transaction log
            TransactionLog.LogTransaction("ACC123", TransactionType.EXTERNALTRANSFER, externalTransfer);

            // Act
            externalTransferService.ProcessPendingTransfers();

            // Assert
            // The ExpectedException attribute is used to check for the ArgumentException
        }
    }
}


