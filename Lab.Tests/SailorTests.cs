using System;
using System.Collections.Generic;
using Lab;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Lab.Tests
{
    [TestClass]
    public class SailorTests
    {
        [TestMethod]
        public void Sailor_Constructor_ShouldSetProperties()
        {
            // Arrange & Act
            var sailor = new Sailor("John", 5, "Mechanic", true);

            // Assert
            Assert.AreEqual("John", sailor.Name);
            Assert.AreEqual(5, sailor.Experience);
            Assert.AreEqual("Mechanic", sailor.Specialization);
            Assert.IsTrue(sailor.IsCertified);
        }

        [TestMethod]
        public void Sailor_CanBeUncertified()
        {
            // Arrange & Act
            var sailor = new Sailor("Mike", 2, "Cook", false);

            // Assert
            Assert.IsFalse(sailor.IsCertified);
        }

        [TestMethod]
        public void MSailor_ShouldFormatCorrectly()
        {
            // Arrange
            var sailors = new List<Sailor>
            {
                new Sailor("John", 5, "Mechanic", true)
            };

            // Act
            var result = Program.MSailor(sailors);

            // Assert
            Assert.AreEqual("John, 5, Mechanic, True;", result);
        }

        [TestMethod]
        public void MSailor_WithMultipleSailors_ShouldConcatenate()
        {
            // Arrange
            var sailors = new List<Sailor>
            {
                new Sailor("John", 5, "Mechanic", true),
                new Sailor("Mike", 2, "Cook", false)
            };

            // Act
            var result = Program.MSailor(sailors);

            // Assert
            Assert.AreEqual("John, 5, Mechanic, True;Mike, 2, Cook, False;", result);
        }
    }
}