using Lab6Functions;
using NUnit.Framework;

namespace Lab6Tests
{
    // Тесты функции перевода дюймов в сантиметры
    [TestFixture]
    public class InchesToCmTest
    {
        [TestCase(1, 2.54)]
        [TestCase(10, 25.4)]
        [TestCase(0, 0)]        // граница: ноль дюймов — это допустимо
        [TestCase(0.5, 1.27)]   // дробное значение
        public void InchesToCmTest_NormalCase(double inches, double expected)
        {
            var math = new MathFunctions();
            // для дробных чисел сравниваем с допуском 0.0001
            Assert.AreEqual(expected, math.InchesToCm(inches), 0.0001);
        }

        [Test]
        public void InchesToCmTest_ThrowsOnNegative()
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.InchesToCm(-1));
            Assert.That(exception!.Message, Is.EqualTo("Количество дюймов не может быть отрицательным"));
        }

        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void InchesToCmTest_ThrowsOnNotNumber(double inches)
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.InchesToCm(inches));
            Assert.That(exception!.Message, Is.EqualTo("Количество дюймов должно быть числом"));
        }
    }

    // Тесты функции проверки на чётность
    [TestFixture]
    public class IsEvenTest
    {
        [TestCase(4)]
        [TestCase(0)]
        [TestCase(-2)]
        [TestCase(int.MaxValue - 1)]
        public void IsEvenTest_EvenNumbers(int n)
        {
            var math = new MathFunctions();
            Assert.IsTrue(math.IsEven(n));
        }

        [TestCase(3)]
        [TestCase(-7)]
        [TestCase(int.MaxValue)]
        public void IsEvenTest_OddNumbers(int n)
        {
            var math = new MathFunctions();
            Assert.IsFalse(math.IsEven(n));
        }
    }

    // Тесты функции поиска максимума в массиве
    [TestFixture]
    public class MaxTest
    {
        [TestCase(new int[] { 1, 5, 3 }, 5)]        // максимум в середине
        [TestCase(new int[] { 9, 2, 3 }, 9)]        // максимум первый
        [TestCase(new int[] { 1, 2, 30 }, 30)]      // максимум последний
        [TestCase(new int[] { -5, -2, -9 }, -2)]    // все отрицательные
        [TestCase(new int[] { 7, 7, 7 }, 7)]        // все одинаковые
        [TestCase(new int[] { 42 }, 42)]            // один элемент
        public void MaxTest_NormalCase(int[] numbers, int expected)
        {
            var math = new MathFunctions();
            Assert.AreEqual(expected, math.Max(numbers));
        }

        [Test]
        public void MaxTest_ThrowsOnEmptyArray()
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.Max(new int[0]));
            Assert.That(exception!.Message, Is.EqualTo("Массив пуст"));
        }

        [Test]
        public void MaxTest_ThrowsOnNull()
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.Max(null));
            Assert.That(exception!.Message, Is.EqualTo("Массив не задан"));
        }
    }

    // Тесты функции остатка от деления
    [TestFixture]
    public class ModTest
    {
        [TestCase(10, 3, 1)]   // обычный случай a > b
        [TestCase(3, 10, 3)]   // a < b: остаток равен a
        [TestCase(7, 7, 0)]    // a == b: остаток 0
        [TestCase(0, 5, 0)]    // делимое 0
        [TestCase(-7, 3, -1)]  // отрицательное делимое: в C# знак остатка как у делимого
        public void ModTest_NormalCase(int a, int b, int expected)
        {
            var math = new MathFunctions();
            Assert.AreEqual(expected, math.Mod(a, b));
        }

        [Test]
        public void ModTest_ThrowsOnZeroDivisor()
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.Mod(10, 0));
            Assert.That(exception!.Message, Is.EqualTo("Делитель должен быть положительным числом"));
        }

        [Test]
        public void ModTest_ThrowsOnNegativeDivisor()
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.Mod(10, -3));
            Assert.That(exception!.Message, Is.EqualTo("Делитель должен быть положительным числом"));
        }

        [Test]
        public void ModTest_DoesNotThrowOnPositiveDivisor()
        {
            var math = new MathFunctions();
            Assert.DoesNotThrow(() => math.Mod(10, 3));
        }
    }
}
