using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MyLib.Core.Test
{
    [TestClass]
    public class CalculatorTests
    {
        [TestMethod]
        [TestCategory("Unit")]
        public void Sum_AddsBothValues()
        {
            Assert.AreEqual(5, Calculator.Sum(2, 3));
        }

        [TestMethod]
        [TestCategory("Unit")]
        public void IsPositive_ReturnsTrueForPositive_AndFalseForZero()
        {
            Assert.IsTrue(Calculator.IsPositive(1));
            Assert.IsFalse(Calculator.IsPositive(0));
            Assert.IsFalse(Calculator.IsPositive(-1));
        }

        [TestMethod]
        [TestCategory("Unit")]
        public void Multiply_ReturnsProduct()
        {
            Assert.AreEqual(12, Calculator.Multiply(3, 4));
        }

        [TestMethod]
        [TestCategory("Unit")]
        public void Max_ReturnsLargerValue()
        {
            Assert.AreEqual(7, Calculator.Max(7, 3));
            Assert.AreEqual(7, Calculator.Max(3, 7));
            Assert.AreEqual(4, Calculator.Max(4, 4));
        }

        [TestMethod]
        [TestCategory("Unit")]
        public void IsEven_DetectsEvenAndOddValues()
        {
            Assert.IsTrue(Calculator.IsEven(4));
            Assert.IsFalse(Calculator.IsEven(5));
        }
    }
}
