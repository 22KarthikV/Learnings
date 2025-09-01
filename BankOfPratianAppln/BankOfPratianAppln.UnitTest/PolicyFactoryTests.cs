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
    public class PolicyFactoryTests
    {
        private PolicyFactory _policyFactory;

        [TestInitialize]
        public void Setup()
        {
            // Initialize the singleton instance of PolicyFactory
            _policyFactory = PolicyFactory.GetInstance();
        }

        [TestMethod]
        public void Test_CreatePolicy_ValidCombination_ReturnsPolicy()
        {
            // Arrange
            string accountType = "SAVINGS";
            string privilege = "REGULAR";

            // Act
            IPolicy policy = _policyFactory.CreatePolicy(accountType, privilege);

            // Assert
            Assert.IsNotNull(policy, "Policy should not be null for a valid combination.");
            Assert.AreEqual(5000.0, policy.GetMinBalance(), "Minimum balance for SAVINGS-REGULAR policy is incorrect.");
            Assert.AreEqual(4.0, policy.GetRateOfInterest(), "Rate of interest for SAVINGS-REGULAR policy is incorrect.");
        }

        [TestMethod]
        public void Test_CreatePolicy_InvalidCombination_ThrowsInvalidPolicyTypeException()
        {
            // Arrange
            string accountType = "INVALID";
            string privilege = "INVALID";

            // Act & Assert
            Assert.ThrowsException<InvalidPolicyTypeException>(() =>
                _policyFactory.CreatePolicy(accountType, privilege),
                "InvalidPolicyTypeException should be thrown for invalid policy type.");
        }

        [TestMethod]
        public void Test_CreatePolicy_ValidCombination_ReturnsCorrectPolicy()
        {
            // Arrange
            string accountType = "CURRENT";
            string privilege = "PREMIUM";

            // Act
            IPolicy policy = _policyFactory.CreatePolicy(accountType, privilege);

            // Assert
            Assert.IsNotNull(policy, "Policy should not be null for a valid combination.");
            Assert.AreEqual(300000.0, policy.GetMinBalance(), "Minimum balance for CURRENT-PREMIUM policy is incorrect.");
            Assert.AreEqual(2.75, policy.GetRateOfInterest(), "Rate of interest for CURRENT-PREMIUM policy is incorrect.");
        }
    }
}
