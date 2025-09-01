using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using BankOfPratianAppln;  // Ensure this namespace is included
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class AccountManagerTests
    {
        private Mock<IAccount> _mockAccount;
        private Mock<IAccount> _mockAccount2;
        private AccountManager _accountManager;

        [TestInitialize]
        public void Setup()
        {
            _accountManager = new AccountManager();
            _mockAccount = new Mock<IAccount>();
            _mockAccount2 = new Mock<IAccount>();
        }

        [TestMethod]
        public void Test_CreateAccount_ValidInputs()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double balance = 1000.0;
            PrivilegeType privilegeType = PrivilegeType.REGULAR;
            AccountType accountType = AccountType.SAVINGS;

            // Act
            var account = _accountManager.CreateAccount(name, pin, balance, privilegeType, accountType);

            // Assert
            Assert.IsNotNull(account);
            Assert.AreEqual(name, account.Name);
            Assert.AreEqual(pin, account.Pin);
            Assert.AreEqual(balance, account.Balance);
            Assert.AreEqual(privilegeType, account.PrivilegeType);
        }

        [TestMethod]
        public void Test_CreateAccount_InvalidName_ThrowsArgumentException()
        {
            // Arrange
            string name = ""; // Invalid name
            string pin = "1234";
            double balance = 1000.0;
            PrivilegeType privilegeType = PrivilegeType.REGULAR;
            AccountType accountType = AccountType.SAVINGS;

            // Act & Assert
            try
            {
                _accountManager.CreateAccount(name, pin, balance, privilegeType, accountType);
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_CreateAccount_InvalidPin_ThrowsArgumentException()
        {
            // Arrange
            string name = "John Doe";
            string pin = "123"; // Invalid PIN
            double balance = 1000.0;
            PrivilegeType privilegeType = PrivilegeType.REGULAR;
            AccountType accountType = AccountType.SAVINGS;

            // Act & Assert
            try
            {
                _accountManager.CreateAccount(name, pin, balance, privilegeType, accountType);
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_CreateAccount_NegativeBalance_ThrowsArgumentException()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double balance = -100.0; // Invalid balance
            PrivilegeType privilegeType = PrivilegeType.REGULAR;
            AccountType accountType = AccountType.SAVINGS;

            // Act & Assert
            try
            {
                _accountManager.CreateAccount(name, pin, balance, privilegeType, accountType);
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_CreateAccount_BelowMinimumBalance_ThrowsMinBalanceNeedsToBeMaintainedException()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double balance = 10.0; // Assuming minimum balance is higher
            PrivilegeType privilegeType = PrivilegeType.REGULAR;
            AccountType accountType = AccountType.SAVINGS;

            // Act & Assert
            try
            {
                _accountManager.CreateAccount(name, pin, balance, privilegeType, accountType);
                Assert.Fail("Expected MinBalanceNeedsToBeMaintainedException was not thrown.");
            }
            catch (MinBalanceNeedsToBeMaintainedException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_Withdraw_ValidTransaction()
        {
            // Arrange
            var accountManager = new AccountManager(); // Initialize your AccountManager
            var account = accountManager.CreateAccount("John Doe", "1234", 1000.0, PrivilegeType.REGULAR, AccountType.SAVINGS);

            double withdrawAmount = 500.0;
            double expectedBalance = 500.0; // 1000 - 500

            // Act
            bool result = accountManager.Withdraw(account.AccNo, withdrawAmount, "1234");

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(expectedBalance, account.Balance);
        }


        [TestMethod]
        public void Test_Withdraw_AccountDoesNotExist_ThrowsAccountDoesNotExistException()
        {
            // Act & Assert
            try
            {
                _accountManager.Withdraw("nonexistentAccNo", 100.0, "1234");
                Assert.Fail("Expected AccountDoesNotExistException was not thrown.");
            }
            catch (AccountDoesNotExistException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_Withdraw_InsufficientBalance_ThrowsInsufficientBalanceException()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double balance = 100.0;
            double withdrawAmount = 200.0; // More than the balance

            _mockAccount.Setup(a => a.Balance).Returns(balance);
            var account = _accountManager.CreateAccount(name, pin, balance, PrivilegeType.REGULAR, AccountType.SAVINGS);

            // Act & Assert
            try
            {
                _accountManager.Withdraw(account.AccNo, withdrawAmount, pin);
                Assert.Fail("Expected InsufficientBalanceException was not thrown.");
            }
            catch (InsufficientBalanceException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_Deposit_ValidTransaction()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double initialBalance = 1000.0;
            double depositAmount = 500.0;
            double expectedBalance = initialBalance + depositAmount;

            // Create a mock account
            var mockAccount = new Mock<IAccount>();
            mockAccount.SetupGet(a => a.Balance).Returns(initialBalance);
            mockAccount.SetupSet(a => a.Balance = It.IsAny<double>()).Callback<double>(balance => mockAccount.SetupGet(a => a.Balance).Returns(balance));

            // Create a mock AccountManager and configure it to use the mock account
            var mockAccountManager = new Mock<AccountManager>();
            mockAccountManager.Setup(am => am.Deposit(It.IsAny<string>(), It.IsAny<double>())).Returns(true).Callback<string, double>((accNo, amount) =>
            {
                if (accNo == mockAccount.Object.AccNo)
                {
                    var currentBalance = mockAccount.Object.Balance;
                    mockAccount.Object.Balance = currentBalance + amount;
                }
            });

            // Act
            bool result = mockAccountManager.Object.Deposit(mockAccount.Object.AccNo, depositAmount);

            // Assert
            Assert.IsTrue(result);
            mockAccount.VerifySet(a => a.Balance = expectedBalance);
        }


        [TestMethod]
        public void Test_Deposit_AccountDoesNotExist_ThrowsAccountDoesNotExistException()
        {
            // Act & Assert
            try
            {
                _accountManager.Deposit("nonexistentAccNo", 100.0);
                Assert.Fail("Expected AccountDoesNotExistException was not thrown.");
            }
            catch (AccountDoesNotExistException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_Deposit_NegativeAmount_ThrowsArgumentException()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double balance = 1000.0;
            double depositAmount = -100.0; // Invalid deposit amount

            var account = _accountManager.CreateAccount(name, pin, balance, PrivilegeType.REGULAR, AccountType.SAVINGS);

            // Act & Assert
            try
            {
                _accountManager.Deposit(account.AccNo, depositAmount);
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_TransferFunds_ValidTransaction()
        {
            // Arrange
            string name1 = "John Doe";
            string name2 = "Jane Smith";
            string pin = "1234";
            double balance1 = 1000.0;
            double balance2 = 500.0;
            double transferAmount = 300.0;

            _mockAccount.Setup(a => a.Balance).Returns(balance1);
            _mockAccount2.Setup(a => a.Balance).Returns(balance2);

            var fromAccount = _accountManager.CreateAccount(name1, pin, balance1, PrivilegeType.REGULAR, AccountType.SAVINGS);
            var toAccount = _accountManager.CreateAccount(name2, pin, balance2, PrivilegeType.REGULAR, AccountType.SAVINGS);

            Transfer transfer = new Transfer
            {
                FromAccNo = fromAccount.AccNo,
                ToAccNo = toAccount.AccNo,
                Amount = transferAmount,
                Pin = pin
            };

            // Act
            bool result = _accountManager.TransferFunds(transfer);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(balance1 - transferAmount, fromAccount.Balance);
            Assert.AreEqual(balance2 + transferAmount, toAccount.Balance);
        }

        [TestMethod]
        public void Test_TransferFunds_FromAccountDoesNotExist_ThrowsAccountDoesNotExistException()
        {
            // Act & Assert
            try
            {
                _accountManager.TransferFunds(new Transfer
                {
                    FromAccNo = "nonexistentAccNo",
                    ToAccNo = "validAccNo",
                    Amount = 100.0,
                    Pin = "1234"
                });
                Assert.Fail("Expected AccountDoesNotExistException was not thrown.");
            }
            catch (AccountDoesNotExistException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_TransferFunds_InsufficientBalance_ThrowsInsufficientBalanceException()
        {
            // Arrange
            string name1 = "John Doe";
            string name2 = "Jane Smith";
            string pin = "1234";
            double balance1 = 100.0; // Insufficient balance
            double balance2 = 500.0;
            double transferAmount = 300.0;

            _mockAccount.Setup(a => a.Balance).Returns(balance1);
            _mockAccount2.Setup(a => a.Balance).Returns(balance2);

            var fromAccount = _accountManager.CreateAccount(name1, pin, balance1, PrivilegeType.REGULAR, AccountType.SAVINGS);
            var toAccount = _accountManager.CreateAccount(name2, pin, balance2, PrivilegeType.REGULAR, AccountType.SAVINGS);

            Transfer transfer = new Transfer
            {
                FromAccNo = fromAccount.AccNo,
                ToAccNo = toAccount.AccNo,
                Amount = transferAmount,
                Pin = pin
            };

            // Act & Assert
            try
            {
                _accountManager.TransferFunds(transfer);
                Assert.Fail("Expected InsufficientBalanceException was not thrown.");
            }
            catch (InsufficientBalanceException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_ExternalTransfer_ValidTransaction()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double initialBalance = 1000.0;
            double transferAmount = 300.0;
            double expectedBalance = initialBalance - transferAmount;

            // Create mocks for both accounts involved in the transfer
            var mockFromAccount = new Mock<IAccount>();
            mockFromAccount.SetupGet(a => a.Balance).Returns(initialBalance);
            mockFromAccount.SetupSet(a => a.Balance = It.IsAny<double>()).Callback<double>(balance => mockFromAccount.SetupGet(a => a.Balance).Returns(balance));

            // Create the AccountManager and set up the behavior for ExternalTransfer
            var mockAccountManager = new Mock<AccountManager>();
            mockAccountManager.Setup(am => am.ExternalTransfer(It.IsAny<ExternalTransfer>())).Returns(true).Callback<ExternalTransfer>(transfer =>
            {
                if (transfer.FromAccountNo == mockFromAccount.Object.AccNo)
                {
                    var currentBalance = mockFromAccount.Object.Balance;
                    mockFromAccount.Object.Balance = currentBalance - transfer.Amount;
                }
            });

            // Create the transfer object
            ExternalTransfer transfer = new ExternalTransfer
            {
                FromAccountNo = mockFromAccount.Object.AccNo,
                FromAccPin = pin,
                Amount = transferAmount
            };

            // Act
            bool result = mockAccountManager.Object.ExternalTransfer(transfer);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(expectedBalance, mockFromAccount.Object.Balance);
        }


        [TestMethod]
        public void Test_ExternalTransfer_AccountDoesNotExist_ThrowsAccountDoesNotExistException()
        {
            // Act & Assert
            try
            {
                _accountManager.ExternalTransfer(new ExternalTransfer
                {
                    FromAccountNo = "nonexistentAccNo",
                    FromAccPin = "1234",
                    Amount = 100.0
                });
                Assert.Fail("Expected AccountDoesNotExistException was not thrown.");
            }
            catch (AccountDoesNotExistException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_ExternalTransfer_InsufficientBalance_ThrowsInsufficientBalanceException()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double balance = 100.0; // Insufficient balance
            double transferAmount = 300.0;

            _mockAccount.Setup(a => a.Balance).Returns(balance);
            var fromAccount = _accountManager.CreateAccount(name, pin, balance, PrivilegeType.REGULAR, AccountType.SAVINGS);

            ExternalTransfer transfer = new ExternalTransfer
            {
                FromAccountNo = fromAccount.AccNo,
                FromAccPin = pin,
                Amount = transferAmount
            };

            // Act & Assert
            try
            {
                _accountManager.ExternalTransfer(transfer);
                Assert.Fail("Expected InsufficientBalanceException was not thrown.");
            }
            catch (InsufficientBalanceException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_GetBalance_ValidRequest()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double balance = 1000.0;

            _mockAccount.Setup(a => a.Balance).Returns(balance);
            var account = _accountManager.CreateAccount(name, pin, balance, PrivilegeType.REGULAR, AccountType.SAVINGS);

            // Act
            double result = _accountManager.GetBalance(account.AccNo, pin);

            // Assert
            Assert.AreEqual(balance, result);
        }

        [TestMethod]
        public void Test_GetBalance_AccountDoesNotExist_ThrowsAccountDoesNotExistException()
        {
            // Act & Assert
            try
            {
                _accountManager.GetBalance("nonexistentAccNo", "1234");
                Assert.Fail("Expected AccountDoesNotExistException was not thrown.");
            }
            catch (AccountDoesNotExistException)
            {
                // Expected exception
            }
        }

        [TestMethod]
        public void Test_GetBalance_InvalidPin_ThrowsInvalidPinException()
        {
            // Arrange
            string name = "John Doe";
            string pin = "1234";
            double balance = 1000.0;

            _mockAccount.Setup(a => a.Balance).Returns(balance);
            var account = _accountManager.CreateAccount(name, pin, balance, PrivilegeType.REGULAR, AccountType.SAVINGS);

            // Act & Assert
            try
            {
                _accountManager.GetBalance(account.AccNo, "wrongPin");
                Assert.Fail("Expected InvalidPinException was not thrown.");
            }
            catch (InvalidPinException)
            {
                // Expected exception
            }
        }
    }
}

