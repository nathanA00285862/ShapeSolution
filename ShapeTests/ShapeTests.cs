using ShapeLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ShapeLibrary.Tests
{
    [TestClass] // Added TestClass attribute to follow MSTest convention
    public class ShapeTests
    {
        [TestMethod]
        public void Square_CalculateArea_ReturnsCorrectValue()
        {
            var square = new Square(5);
            Assert.AreEqual(25, square.CalculateArea());
        }

        [TestMethod]
        public void Square_CalculatePerimeter_ReturnsCorrectValue()
        {
            var square = new Square(5);
            Assert.AreEqual(20, square.CalculatePerimeter());
        }

        [TestMethod]
        public void Rectangle_CalculateArea_ReturnsCorrectValue()
        {
            var rectangle = new Rectangle(4, 6);
            Assert.AreEqual(24, rectangle.CalculateArea());
        }

        [TestMethod]
        public void Rectangle_CalculatePerimeter_ReturnsCorrectValue()
        {
            var rectangle = new Rectangle(4, 6);
            Assert.AreEqual(20, rectangle.CalculatePerimeter());
        }

        [TestMethod]
        public void Triangle_CalculateArea_ReturnsCorrectValue()
        {
            var triangle = new Triangle(3, 4, 5);
            // Use a small delta for floating-point comparison due to Heron's formula
            Assert.AreEqual(6, triangle.CalculateArea(), 0.0001);
        }

        [TestMethod]
        public void Triangle_CalculatePerimeter_ReturnsCorrectValue()
        {
            var triangle = new Triangle(3, 4, 5);
            Assert.AreEqual(12, triangle.CalculatePerimeter());
        }
    }
}