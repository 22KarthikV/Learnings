using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using BankOfPratianAppln;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class AccountTests
    {
        private TestAccount _testAccount;

        [TestInitialize]
        public void Setup()
        {
            // Initialize TestAccount with a specific AccNo
            _testAccount = new TestAccount("123456");
        }

        [TestMethod]
        public void Test_AccNo_Property()
        {
            // Act
            string actualAccNo = _testAccount.AccNo;

            // Assert
            Assert.AreEqual("123456", actualAccNo);
        }

        [TestMethod]
        public void Test_Name_Property()
        {
            // Arrange
            string expectedName = "John Doe";
            _testAccount.Name = expectedName;

            // Act
            string actualName = _testAccount.Name;

            // Assert
            Assert.AreEqual(expectedName, actualName);
        }

        [TestMethod]
        public void Test_Pin_Property()
        {
            // Arrange
            string expectedPin = "1234";
            _testAccount.Pin = expectedPin;

            // Act
            string actualPin = _testAccount.Pin;

            // Assert
            Assert.AreEqual(expectedPin, actualPin);
        }

        [TestMethod]
        public void Test_Active_Property()
        {
            // Arrange
            bool expectedActive = true;
            _testAccount.Active = expectedActive;

            // Act
            bool actualActive = _testAccount.Active;

            // Assert
            Assert.AreEqual(expectedActive, actualActive);
        }

        [TestMethod]
        public void Test_DateOfOpening_Property()
        {
            // Arrange
            DateTime expectedDate = DateTime.Now;
            _testAccount.DateOfOpening = expectedDate;

            // Act
            DateTime actualDate = _testAccount.DateOfOpening;

            // Assert
            Assert.AreEqual(expectedDate, actualDate);
        }

        [TestMethod]
        public void Test_Balance_Property()
        {
            // Arrange
            double expectedBalance = 1000.0;
            _testAccount.Balance = expectedBalance;

            // Act
            double actualBalance = _testAccount.Balance;

            // Assert
            Assert.AreEqual(expectedBalance, actualBalance);
        }

        [TestMethod]
        public void Test_PrivilegeType_Property()
        {
            // Arrange
            PrivilegeType expectedPrivilegeType = PrivilegeType.PREMIUM;
            _testAccount.PrivilegeType = expectedPrivilegeType;

            // Act
            PrivilegeType actualPrivilegeType = _testAccount.PrivilegeType;

            // Assert
            Assert.AreEqual(expectedPrivilegeType, actualPrivilegeType);
        }

        [TestMethod]
        public void Test_GetAccType_Method()
        {
            // Act
            string accType = _testAccount.GetAccType();

            // Assert
            Assert.AreEqual("TestAccountType", accType);
        }

        [TestMethod]
        public void Test_Open_Method()
        {
            // Act
            bool isOpened = _testAccount.Open();

            // Assert
            Assert.IsTrue(isOpened);
        }

        [TestMethod]
        public void Test_Close_Method()
        {
            // Act
            bool isClosed = _testAccount.Close();

            // Assert
            Assert.IsTrue(isClosed);
        }
    }
}
