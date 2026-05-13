using Xunit;
using CalculatorApp;

namespace CalculatorApp.Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Test_Add()
        {
            // Arrange (Подготовка)
            var calc = new Calculator();

            // Act (Действие)
            var result = calc.Add(10, 5);

            // Assert (Проверка)
            Assert.Equal(15, result);
        }
    }
}