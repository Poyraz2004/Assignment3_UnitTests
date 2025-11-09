using NUnit.Framework;
using Tut2_s29979;

namespace Tut2_s29979_Tests
{
    public class Tests
    {
        // ---- Sphere ----
        private readonly IShape sphere = new Sphere(5);

        [Test]
        public void TestSphereCalculateArea()
        {
            
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        // ---- Cube ----
        [Test]
        public void TestCubeCalculateArea()
        {
            var cube = new Cube(4);
            
            Assert.That(cube.CalculateArea(), Is.EqualTo(96).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            var cube = new Cube(4);
            
            Assert.That(cube.CalculateVolume(), Is.EqualTo(64).Within(0.001));
        }

        // ---- Cylinder ----
        [Test]
        public void TestCylinderCalculateArea()
        {
            var cylinder = new Cylinder(3, 7);
            
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.496).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            var cylinder = new Cylinder(3, 7);
            
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
        }

        // ---- Rectangle ----
        [Test]
        public void TestRectangleCalculateArea()
        {
            var rectangle = new Rectangle(4, 8);
            
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(32).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateVolume()
        {
            var rectangle = new Rectangle(4, 8);
            
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0).Within(0.001));
        }
    }
}
