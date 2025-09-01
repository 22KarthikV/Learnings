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
    public class ExternalBankServiceFactoryTests
    {
        [TestMethod]
        public void Test_GetInstance_SingletonBehavior()
        {
            // Act
            var instance1 = ExternalBankServiceFactory.GetInstance();
            var instance2 = ExternalBankServiceFactory.GetInstance();

            // Assert
            Assert.AreSame(instance1, instance2, "ExternalBankServiceFactory should follow Singleton pattern.");
        }

        [TestMethod]
        public void Test_CreateExternalBankService_ValidBankCode()
        {
            // Arrange
            var factory = ExternalBankServiceFactory.GetInstance();

            // Act
            var iciciService = factory.CreateExternalBankService("ICICI");
            var citiService = factory.CreateExternalBankService("CITI");

            // Assert
            Assert.IsInstanceOfType(iciciService, typeof(ICICIBankService), "ICICI bank service should be of type ICICIBankService.");
            Assert.IsInstanceOfType(citiService, typeof(CITIBankService), "CITI bank service should be of type CITIBankService.");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test_CreateExternalBankService_InvalidBankCode()
        {
            // Arrange
            var factory = ExternalBankServiceFactory.GetInstance();

            // Act
            factory.CreateExternalBankService("INVALID");

            // Assert is handled by the ExpectedException attribute
        }
    }
}

