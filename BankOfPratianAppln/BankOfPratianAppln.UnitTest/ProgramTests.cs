using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankOfPratianAppln;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Reflection;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class ProgramTests
    {
        private StringWriter _consoleOutput;
        private StringReader _consoleInput;
        private Mock<AccountManager> _mockAccountManager;

        [TestInitialize]
        public void Setup()
        {
            _consoleOutput = new StringWriter();
            _consoleInput = new StringReader(string.Empty);

            Console.SetOut(_consoleOutput);
            Console.SetIn(_consoleInput);

            // Initialize the mock AccountManager
            _mockAccountManager = new Mock<AccountManager>();

            // Use reflection to set the private or protected field in the Program class
            var field = typeof(Program).GetField("accountManager", BindingFlags.Static | BindingFlags.NonPublic);
            field.SetValue(null, _mockAccountManager.Object);
        }



        [TestCleanup]
        public void Cleanup()
        {
            _consoleOutput.Dispose();
            _consoleInput.Dispose();
        }

        [TestMethod]
        public void Test_MainMenu_ValidChoice_AccountOperations()
        {
            // Arrange
            string input = "1\n";
            Console.SetIn(new StringReader(input));

            // Act
            Program.Main(new string[] { });

            // Assert
            var output = _consoleOutput.ToString();
            Assert.IsTrue(output.Contains("=== Account Operations Menu ==="), "Expected Account Operations Menu to be displayed.");
        }

        [TestMethod]
        public void Test_CreateAccount_Success()
        {
            // Arrange
            string input = "1\nJohn Doe\n1234\n1000\nREGULAR\nSAVINGS\n";
            Console.SetIn(new StringReader(input));
            Console.SetOut(_consoleOutput);

            var mockAccount = new Mock<IAccount>();
            mockAccount.Setup(a => a.AccNo).Returns("123456");

            _mockAccountManager.Setup(m => m.CreateAccount(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<PrivilegeType>(), It.IsAny<AccountType>()))
                .Returns(mockAccount.Object);

            // Act
            Program.Main(new string[] { });

            // Assert
            var output = _consoleOutput.ToString();
            Assert.IsTrue(output.Contains("Account created successfully. Account number: 123456"), "Expected account creation success message.");
        }




        [TestMethod]
        public void Test_CheckBalance_Success()
        {
            // Arrange
            string input = "2\n123456\n1234\n";
            Console.SetIn(new StringReader(input));
            Console.SetOut(_consoleOutput);

            _mockAccountManager.Setup(m => m.GetBalance(It.IsAny<string>(), It.IsAny<string>())).Returns(1000.0);

            // Act
            Program.Main(new string[] { });

            // Assert
            var output = _consoleOutput.ToString();
            Assert.IsTrue(output.Contains("Account Balance: 1000"), "Expected balance output.");
        }

        [TestMethod]
        public void Test_Deposit_Success()
        {
            // Arrange
            string input = "2\n123456\n500\n";
            Console.SetIn(new StringReader(input));
            Console.SetOut(_consoleOutput);

            _mockAccountManager.Setup(m => m.Deposit(It.IsAny<string>(), It.IsAny<double>())).Returns(true);

            // Act
            Program.Main(new string[] { });

            // Assert
            var output = _consoleOutput.ToString();
            Assert.IsTrue(output.Contains("Deposit successful."), "Expected deposit success message.");
        }

        [TestMethod]
        public void Test_Withdraw_Success()
        {
            // Arrange
            string input = "2\n123456\n200\n1234\n";
            Console.SetIn(new StringReader(input));
            Console.SetOut(_consoleOutput);

            _mockAccountManager.Setup(m => m.Withdraw(It.IsAny<string>(), It.IsAny<double>(), It.IsAny<string>())).Returns(true);

            // Act
            Program.Main(new string[] { });

            // Assert
            var output = _consoleOutput.ToString();
            Assert.IsTrue(output.Contains("Withdrawal successful."), "Expected withdrawal success message.");
        }

        [TestMethod]
        public void Test_TransferFunds_Success()
        {
            // Arrange
            string input = "2\n123456\n654321\n300\n1234\n";
            Console.SetIn(new StringReader(input));
            Console.SetOut(_consoleOutput);

            _mockAccountManager.Setup(m => m.TransferFunds(It.IsAny<Transfer>())).Returns(true);

            // Act
            Program.Main(new string[] { });

            // Assert
            var output = _consoleOutput.ToString();
            Assert.IsTrue(output.Contains("Transfer successful."), "Expected transfer success message.");
        }

        [TestMethod]
        public void Test_ExternalTransfer_Success()
        {
            // Arrange
            string input = "2\n123456\n500\n1234\n1234567890\nICICI\nICICI Bank\n";
            Console.SetIn(new StringReader(input));
            Console.SetOut(_consoleOutput);

            _mockAccountManager.Setup(m => m.ExternalTransfer(It.IsAny<ExternalTransfer>())).Returns(true);

            // Act
            Program.Main(new string[] { });

            // Assert
            var output = _consoleOutput.ToString();
            Assert.IsTrue(output.Contains("External transfer initiated successfully."), "Expected external transfer success message.");
        }

        [TestMethod]
        public void Test_PrintAccountTransactions()
        {
            // Arrange
            string input = "3\n123456\n";
            Console.SetIn(new StringReader(input));
            Console.SetOut(_consoleOutput);

            // Act
            Program.Main(new string[] { });

            // Assert
            var output = _consoleOutput.ToString();
            Assert.IsTrue(output.Contains("Printing transactions for account 123456"), "Expected output for account transactions.");
        }

        [TestMethod]
        public void Test_PrintTransactionsByType()
        {
            // Arrange
            string input = "3\nDEPOSIT\n";
            Console.SetIn(new StringReader(input));
            Console.SetOut(_consoleOutput);

            // Act
            Program.Main(new string[] { });

            // Assert
            var output = _consoleOutput.ToString();
            Assert.IsTrue(output.Contains("Printing transactions of type DEPOSIT"), "Expected output for transactions by type.");
        }

        [TestMethod]
        public void Test_ExitProgram()
        {
            // Arrange
            string input = "0\n";
            Console.SetIn(new StringReader(input));

            // Act
            Program.Main(new string[] { });

            // Assert
            // Exiting the program is not directly testable; however, you can verify that the loop is broken and the application exits.
            // This might need manual verification or a different approach for testing exit behavior.
        }
    }
}

