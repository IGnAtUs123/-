using System;
using System.Collections.Generic;
using Lab;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Lab.Tests
{
    [TestClass]
    public class CaptainTests
    {
        [TestMethod]
        public void Captain_Constructor_ShouldSetProperties()
        {
            // Arrange & Act
            var captain = new Captain("Smith", 20, 15, "International");

            // Assert
            Assert.AreEqual("Smith", captain.Name);
            Assert.AreEqual(20, captain.Experience);
            Assert.AreEqual(15, captain.ShipsCommanded);
            Assert.AreEqual("International", captain.CertificationLevel);
        }

        [TestMethod]
        public void Captain_CanHaveZeroShips()
        {
            // Arrange & Act
            var captain = new Captain("NewCaptain", 0, 0, "Trainee");

            // Assert
            Assert.AreEqual(0, captain.ShipsCommanded);
            Assert.AreEqual(0, captain.Experience);
        }

        [TestMethod]
        public void MCaptains_ShouldFormatCorrectly()
        {
            // Arrange
            var captains = new List<Captain>
            {
                new Captain("Smith", 20, 15, "International")
            };

            // Act
            var result = Program.MCaptains(captains);

            // Assert
            Assert.AreEqual("Smith, 20, 15, International;", result);
        }
    }
}