using NUnit.Framework;
using CalculatorApp;
using System;

namespace CalculatorTests
{
    public class Tests
    {
        [Test]
        public void TestAddition()
        {
            var calc = new Calculator(5, 3, '+');
            Assert.That(calc.Execute(), Is.EqualTo(8));
        }

        [Test]
        public void TestSubtraction()
        {
            var calc = new Calculator(10, 4, '-');
            Assert.That(calc.Execute(), Is.EqualTo(6));
        }

        [Test]
        public void TestMultiplication()
        {
            var calc = new Calculator(6, 7, '*');
            Assert.That(calc.Execute(), Is.EqualTo(42));
        }

        [Test]
        public void TestDivision()
        {
            var calc = new Calculator(20, 5, '/');
            Assert.That(calc.Execute(), Is.EqualTo(4));
        }

        [Test]
        public void TestDivisionByZero()
        {
            var calc = new Calculator(10, 0, '/');
            Assert.Throws<DivideByZeroException>(() => calc.Execute());
        }

        [Test]
        public void TestInvalidOperation()
        {
            var calc = new Calculator(4, 2, '%');
            Assert.Throws<InvalidOperationException>(() => calc.Execute());
        }
    }
}