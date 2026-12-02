using GameLab2;
using NUnit.Framework;

namespace Lab6Tests
{
    // ЛР6, задание 3: тесты BigNumber из ЛР2.
    // BigNumber — свой класс без переопределённого Equals, поэтому Assert.AreEqual(n1, n2)
    // сравнил бы ССЫЛКИ на объекты, а не числа. Сравниваем строки: result.ToString().
    [TestFixture]
    public class BigNumberTest
    {
        [TestCase("3712117", "15512900", "19225017")]    // перенос через два разряда
        [TestCase("1000000000", "999999999", "1999999999")]
        [TestCase("999", "1", "1000")]                   // перенос в новый, ещё не существовавший блок
        [TestCase("999999", "1", "1000000")]             // перенос через несколько блоков подряд
        [TestCase("0", "0", "0")]
        public void AddTest(string a, string b, string expected)
        {
            var n1 = new BigNumber(a);
            var n2 = new BigNumber(b);
            var result = n1 + n2;
            Assert.AreEqual(expected, result.ToString());
        }

        [TestCase("3712117", "1911900", "1800217")]      // заём через два разряда подряд
        [TestCase("1000000", "1", "999999")]             // заём через несколько блоков, ведущие нули убираются
        [TestCase("5", "5", "0")]                        // результат ноль
        [TestCase("123456789", "0", "123456789")]
        public void SubTest(string a, string b, string expected)
        {
            var n1 = new BigNumber(a);
            var n2 = new BigNumber(b);
            var result = n1 - n2;
            Assert.AreEqual(expected, result.ToString());
        }

        [Test]
        public void SubTest_ThrowsOnNegativeResult()
        {
            var n1 = new BigNumber("5");
            var n2 = new BigNumber("10");
            var exception = Assert.Throws<InvalidOperationException>(() => { var r = n1 - n2; });
            Assert.That(exception!.Message, Is.EqualTo("Результат вычитания не может быть отрицательным."));
        }

        [TestCase("7135654", 23, "164120042")]           // перенос через все разряды
        [TestCase("999", 2, "1998")]                     // результат длиннее исходного числа
        [TestCase("1000", 1.5, "1500")]                  // дробный множитель
        [TestCase("123", 0, "0")]                        // умножение на ноль
        public void MulTest(string a, double b, string expected)
        {
            var n1 = new BigNumber(a);
            var result = n1 * b;
            Assert.AreEqual(expected, result.ToString());
        }

        [Test]
        public void MulTest_ThrowsOnNegativeMultiplier()
        {
            var n1 = new BigNumber("100");
            var exception = Assert.Throws<ArgumentException>(() => { var r = n1 * -2; });
            Assert.That(exception!.Message, Is.EqualTo("Множитель не должен быть отрицательным."));
        }

        [TestCase("10014217", 3, "3338072")]             // перенос остатка между разрядами
        [TestCase("10", 3, "3")]                         // деление с остатком: остаток отбрасывается
        [TestCase("1000000", 1000, "1000")]              // ведущие нулевые блоки убираются
        [TestCase("5", 10, "0")]                         // делимое меньше делителя
        public void DivTest(string a, double b, string expected)
        {
            var n1 = new BigNumber(a);
            var result = n1 / b;
            Assert.AreEqual(expected, result.ToString());
        }

        [Test]
        public void DivTest_ThrowsOnZero()
        {
            var n1 = new BigNumber("100");
            var exception = Assert.Throws<DivideByZeroException>(() => { var r = n1 / 0; });
            Assert.That(exception!.Message, Is.EqualTo("Деление на ноль или отрицательное число."));
        }

        [TestCase("5", "3")]
        [TestCase("1000", "999")]                        // больше блоков — больше число
        public void CompareTest_Greater(string a, string b)
        {
            Assert.IsTrue(new BigNumber(a) > new BigNumber(b));
            Assert.IsFalse(new BigNumber(a) < new BigNumber(b));
        }

        [Test]
        public void ConstructorTest_ThrowsOnLetters()
        {
            var exception = Assert.Throws<ArgumentException>(() => new BigNumber("12a3"));
            Assert.That(exception!.Message, Is.EqualTo("Строка должна содержать только цифры."));
        }

        [TestCase("000123", "123")]                      // ведущие нули убираются
        [TestCase("", "0")]                              // пустая строка — это ноль
        [TestCase("1 000 000", "1000000")]               // пробелы игнорируются
        public void ConstructorTest_Normalize(string input, string expected)
        {
            Assert.AreEqual(expected, new BigNumber(input).ToString());
        }
    }
}
