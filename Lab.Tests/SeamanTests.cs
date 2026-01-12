using System;
using System.Collections.Generic;
using Lab;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Lab.Tests
{
    [TestClass]
    public class SeamanTests
    {
        [TestMethod]
        public void Seaman_Constructor_ShouldSetProperties()
        {
            // Arrange & Act
            var seaman = new Seaman("John", 5);

            // Assert
            Assert.AreEqual("John", seaman.Name);
            Assert.AreEqual(5, seaman.Experience);
        }

        [TestMethod]
        public void Seaman_ExperienceCanBeZero()
        {
            // Arrange & Act
            var seaman = new Seaman("Newbie", 0);

            // Assert
            Assert.AreEqual(0, seaman.Experience);
        }

        [TestMethod]
        public void Seaman_ExperienceCanBeHighValue()
        {
            // Arrange & Act
            var seaman = new Seaman("Veteran", 40);

            // Assert
            Assert.AreEqual(40, seaman.Experience);
        }
    }
}