using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankOfPratianAppln.UnitTest
{
    [TestClass]
    public class IDGeneratorTests
    {
        [TestMethod]
        public void Test_GenerateID_InitialValue()
        {
            // Arrange
            int expectedInitialValue = 1000;

            // Act
            int id = IDGenerator.GenerateID();

            // Assert
            Assert.AreEqual(expectedInitialValue, id, "The initial ID generated should be 1000.");
        }

        [TestMethod]
        public void Test_GenerateID_Increment()
        {
            // Arrange
            IDGenerator.GenerateID(); // Call once to advance ID from initial value
            int expectedNextValue = 1001;

            // Act
            int nextId = IDGenerator.GenerateID();

            // Assert
            Assert.AreEqual(expectedNextValue, nextId, "The ID generated after the first call should be 1001.");
        }

        [TestMethod]
        public void Test_GenerateID_SequentialValues()
        {
            // Arrange
            IDGenerator.GenerateID(); // Advance ID
            IDGenerator.GenerateID(); // Advance ID
            int expectedValue = 1002;

            // Act
            int id = IDGenerator.GenerateID();

            // Assert
            Assert.AreEqual(expectedValue, id, "The ID should be sequentially incremented.");
        }
    }
}
