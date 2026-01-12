using System;
using System.Collections.Generic;
using Lab;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab.Tests
{
    [TestClass]
    public class ExceptionHandlingTests
    {
        private string testFilePath = "test_exception.txt";
        
        [TestInitialize]
        public void Setup()
        {
            // Очищаем коллекции перед каждым тестом
            Program.seas.Clear();
            Program.sailors.Clear();
            Program.captains.Clear();
            
            // Удаляем тестовый файл
            if (File.Exists(testFilePath))
                File.Delete(testFilePath);
        }
        
        [TestCleanup]
        public void Cleanup()
        {
            // Удаляем тестовый файл после теста
            if (File.Exists(testFilePath))
                File.Delete(testFilePath);
        }
        
        [TestMethod]
        public void SaveDataToFile_WithInvalidPath_ShouldHandleException()
        {
            // Arrange
            Program.seas.Add(new Sea { Name = "Test", Deep = 100, Sault = 35 });
            
            // Act & Assert
            try
            {
                FileService.SaveToFile("/invalid/path/test.txt", "test");
                Assert.Fail("Должно было быть исключение");
            }
            catch (UnauthorizedAccessException)
            {
                // Ожидаемое исключение
            }
            catch (IOException)
            {
                // Также возможная ошибка ввода-вывода
            }
        }
        
        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException))]
        public void ReadFromFile_WithNonExistentFile_ShouldThrowFileNotFoundException()
        {
            string nonExistentFile = "nonexistent.txt";
    
            FileService.ReadFromFile(nonExistentFile);
        }       
        
        [TestMethod]
        public void Sea_WithInvalidValuesInConstructor_ShouldBeTested()
        {
            // Arrange & Act
            var sea = new Sea
            {
                Name = "", 
                Deep = double.MinValue,
                Sault = double.MaxValue
            };
            
            // Assert
            Assert.AreEqual("", sea.Name);
            Assert.AreEqual(double.MinValue, sea.Deep);
            Assert.AreEqual(double.MaxValue, sea.Sault);
        }
        
        [TestMethod]
        public void MSea_WithEmptyList_ShouldReturnEmptyString()
        {
            // Arrange
            var emptyList = new List<Sea>();
            
            // Act
            string result = Program.MSea(emptyList);
            
            // Assert
            Assert.AreEqual("", result);
        }
        
        [TestMethod]
        public void MSailor_WithNullProperties_ShouldHandleGracefully()
        {
            // Arrange
            var sailor = new Sailor("", 0, "", false); 
            var sailorsList = new List<Sailor> { sailor };
            
            // Act
            string result = Program.MSailor(sailorsList);
            
            // Assert
            Assert.IsNotNull(result);
        }
    }
}