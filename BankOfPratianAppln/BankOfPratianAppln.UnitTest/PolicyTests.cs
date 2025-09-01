using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class PolicyTests
    {
        private Policy _policy;
        private double _minBalance;
        private double _rateOfInterest;

        [TestInitialize]
        public void Setup()
        {
            // Arrange
            _minBalance = 500.0;
            _rateOfInterest = 3.5;

            // Act
            _policy = new Policy(_minBalance, _rateOfInterest);
        }

        [TestMethod]
        public void Test_GetMinBalance_ReturnsCorrectValue()
        {
            // Act
            double result = _policy.GetMinBalance();

            // Assert
            Assert.AreEqual(_minBalance, result, "GetMinBalance did not return the expected value.");
        }

        [TestMethod]
        public void Test_GetRateOfInterest_ReturnsCorrectValue()
        {
            // Act
            double result = _policy.GetRateOfInterest();

            // Assert
            Assert.AreEqual(_rateOfInterest, result, "GetRateOfInterest did not return the expected value.");
        }
    }
}
