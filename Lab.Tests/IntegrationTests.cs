using System;
using System.Collections.Generic;
using Lab;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab.Tests
{
    [TestClass]
    public class IntegrationTests
    {
        private string testFilePath = "test_integration.txt";
        
        [TestInitialize]
        public void Setup()
        {
            Program.seas.Clear();
            Program.sailors.Clear();
            Program.captains.Clear();
            
            if (File.Exists(testFilePath))
                File.Delete(testFilePath);
        }
        
        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(testFilePath))
                File.Delete(testFilePath);
        }
        
        [TestMethod]
        public void FullIntegrationTest_SaveAndLoad()
        {
            // Arrange
            Program.seas.Add(new Sea { Name = "Карибское", Deep = 2500, Sault = 35.5 });
            Program.sailors.Add(new Sailor("Иван", 5, "Механик", true));
            Program.captains.Add(new Captain("Смит", 20, 15, "Международный"));
            
            // Act - Сохраняем
            string content = $"Seas: {Program.MSea(Program.seas)}\n" +
                           $"Sailor: {Program.MSailor(Program.sailors)}\n" +
                           $"Captain: {Program.MCaptains(Program.captains)}";
            
            File.WriteAllText(testFilePath, content);
            
            // Assert - Проверяем что файл создан
            Assert.IsTrue(File.Exists(testFilePath));
            
            // Act - Загружаем
            string loadedContent = File.ReadAllText(testFilePath);
            
            // Assert - Проверяем содержимое
            StringAssert.Contains(loadedContent, "Карибское");
            StringAssert.Contains(loadedContent, "Иван");
            StringAssert.Contains(loadedContent, "Смит");
        }
        
        [TestMethod]
        public void TestBoundaryValues()
        {
            // Arrange & Act
            var seaWithMaxValues = new Sea
            {
                Name = new string('A', 100), // Длинное имя
                Deep = double.MaxValue,
                Sault = double.MinValue
            };
            
            var sailorWithMaxExperience = new Sailor("Ветеран", int.MaxValue, "Капитан", true);
            
            // Assert
            Assert.AreEqual(int.MaxValue, sailorWithMaxExperience.Experience);
            Assert.AreEqual(double.MaxValue, seaWithMaxValues.Deep);
        }
    }
}