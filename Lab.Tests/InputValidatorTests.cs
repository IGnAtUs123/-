using System;
using System.Collections.Generic;
using Lab;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Lab.Tests
{
    [TestClass]
    public class InputValidatorTests
    {
        [TestMethod]
        public void ParseDouble_WithValidInput_ShouldReturnValue()
        {
            // Arrange
            string input = "123.45";
            
            // Act
            double result = InputValidator.ParseDouble(input, "тест");
            
            // Assert
            Assert.AreEqual(123.45, result);
        }
        
        [TestMethod]
        [ExpectedException(typeof(FormatException))]  // ← Используем старый синтаксис
        public void ParseDouble_WithInvalidInput_ShouldThrowFormatException()
        {
            // Arrange
            string input = "abc";
            
            // Act
            InputValidator.ParseDouble(input, "тест");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]  // ← Используем старый синтаксис
        public void ParseDouble_WithEmptyInput_ShouldThrowArgumentException()
        {
            // Arrange
            string input = "";
            
            // Act
            InputValidator.ParseDouble(input, "тест");
        }
        
        [TestMethod]
        public void ParseDouble_WithNegativeValue_ShouldReturnNegative()
        {
            // Arrange
            string input = "-123.45";
            
            // Act
            double result = InputValidator.ParseDouble(input, "тест");
            
            // Assert
            Assert.AreEqual(-123.45, result);
        }
        
        [TestMethod]
        public void ParseInt_WithValidInput_ShouldReturnValue()
        {
            // Arrange
            string input = "123";
            
            // Act
            int result = InputValidator.ParseInt(input, "тест");
            
            // Assert
            Assert.AreEqual(123, result);
        }
        
        [TestMethod]
        [ExpectedException(typeof(FormatException))]  // ← Используем старый синтаксис
        public void ParseInt_WithInvalidInput_ShouldThrowFormatException()
        {
            // Arrange
            string input = "abc";
            
            // Act
            InputValidator.ParseInt(input, "тест");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]  // ← Используем старый синтаксис
        public void ParseInt_WithEmptyInput_ShouldThrowArgumentException()
        {
            // Arrange
            string input = "";
            
            // Act
            InputValidator.ParseInt(input, "тест");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]  // ← Используем старый синтаксис
        public void ParseInt_WithNegativeInput_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            string input = "-5";
            
            // Act
            InputValidator.ParseInt(input, "стаж");
        }
    }
}