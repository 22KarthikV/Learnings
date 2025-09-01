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
    public class PrivilegeTypeTests
    {
        [TestMethod]
        public void Test_PrivilegeType_EnumValues()
        {
            // Arrange
            var expectedValues = new[] { PrivilegeType.REGULAR, PrivilegeType.GOLD, PrivilegeType.PREMIUM };

            // Act
            var actualValues = (PrivilegeType[])Enum.GetValues(typeof(PrivilegeType));

            // Assert
            CollectionAssert.AreEqual(expectedValues, actualValues, "PrivilegeType enum values do not match the expected values.");
        }

        [TestMethod]
        public void Test_PrivilegeType_EnumValueNames()
        {
            // Arrange
            var expectedNames = new[] { "REGULAR", "GOLD", "PREMIUM" };

            // Act
            var actualNames = Enum.GetNames(typeof(PrivilegeType));

            // Assert
            CollectionAssert.AreEqual(expectedNames, actualNames, "PrivilegeType enum names do not match the expected names.");
        }

        [TestMethod]
        public void Test_PrivilegeType_EnumValue_Count()
        {
            // Arrange
            int expectedCount = 3;

            // Act
            int actualCount = Enum.GetValues(typeof(PrivilegeType)).Length;

            // Assert
            Assert.AreEqual(expectedCount, actualCount, "PrivilegeType enum does not have the expected number of values.");
        }

        [TestMethod]
        public void Test_PrivilegeType_EnumValue_Assignments()
        {
            // Arrange & Act & Assert
            Assert.AreEqual(0, (int)PrivilegeType.REGULAR, "The value of REGULAR should be 0.");
            Assert.AreEqual(1, (int)PrivilegeType.GOLD, "The value of GOLD should be 1.");
            Assert.AreEqual(2, (int)PrivilegeType.PREMIUM, "The value of PREMIUM should be 2.");
        }
    }
}

