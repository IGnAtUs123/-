using System;
using System.Collections.Generic;
using Lab;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Lab.Tests
{
    [TestClass]
    public class SeaTests
    {
        [TestMethod]
        public void Sea_Constructor_ShouldSetProperties()
        {
            // Arrange & Act
            var sea = new Sea
            {
                Name = "Test Sea",
                Deep = 1000.5,
                Sault = 35.2
            };

            // Assert
            Assert.AreEqual("Test Sea", sea.Name);
            Assert.AreEqual(1000.5, sea.Deep);
            Assert.AreEqual(35.2, sea.Sault);
        }

        [TestMethod]
        public void Sea_ToStringEquivalent_ShouldFormatCorrectly()
        {
            // Arrange
            var sea = new Sea
            {
                Name = "Test Sea",
                Deep = 1000.5,
                Sault = 35.2
            };
            var seas = new List<Sea> { sea };

            // Act
            var result = Program.MSea(seas);

            // Assert
            Assert.AreEqual("Test Sea, 1000.5, 35.2;", result);
        }

        [TestMethod]
        public void MSea_WithMultipleSeas_ShouldConcatenateCorrectly()
        {
            // Arrange
            var seas = new List<Sea>
            {
                new Sea { Name = "Sea1", Deep = 100, Sault = 30 },
                new Sea { Name = "Sea2", Deep = 200, Sault = 35 }
            };

            // Act
            var result = Program.MSea(seas);

            // Assert
            Assert.AreEqual("Sea1, 100, 30;Sea2, 200, 35;", result);
        }

        [TestMethod]
        public void MSea_WithEmptyList_ShouldReturnEmptyString()
        {
            // Arrange
            var seas = new List<Sea>();

            // Act
            var result = Program.MSea(seas);

            // Assert
            Assert.AreEqual("", result);
        }
    }
}
