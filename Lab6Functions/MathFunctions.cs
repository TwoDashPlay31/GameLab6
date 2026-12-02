namespace Lab6Functions
{
    // ЛР6, задание 1. Четыре функции.
    // Способ сообщать об ошибке выбран ОДИН для всех: исключение ArgumentException
    // с понятным текстом. Исключение нельзя "не заметить" (в отличие от кода ошибки,
    // который можно забыть проверить), и его текст легко проверить в тесте.
    public class MathFunctions
    {
        public const double CmPerInch = 2.54;

        // 1. Перевод дюймов в сантиметры
        public double InchesToCm(double inches)
        {
            if (double.IsNaN(inches) || double.IsInfinity(inches))
                throw new ArgumentException("Количество дюймов должно быть числом");

            if (inches < 0)
                throw new ArgumentException("Количество дюймов не может быть отрицательным");

            return inches * CmPerInch;
        }

        // 2. Проверка числа на чётность (для int любое значение корректно)
        public bool IsEven(int n)
        {
            return n % 2 == 0;
        }

        // 3. Наибольшее значение в массиве целых чисел
        public int Max(int[]? numbers)
        {
            if (numbers == null)
                throw new ArgumentException("Массив не задан");

            if (numbers.Length == 0)
                throw new ArgumentException("Массив пуст");

            int max = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                    max = numbers[i];
            }
            return max;
        }

        // 4. Остаток от деления
        public int Mod(int a, int b)
        {
            if (b <= 0)
                throw new ArgumentException("Делитель должен быть положительным числом");

            return a % b;
        }
    }
}
