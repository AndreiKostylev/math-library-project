using MathLibrary;

Console.WriteLine("== Демонстрация работы MathLibrary.dll ==\n");

double x = 10, y = 4;

// Используем статические методы из класса Calculator
Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x, y)}");
Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}");
Console.WriteLine($"Умножение: {x} * {y} = {Calculator.Multiply(x, y)}");
Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}");

// Добавьте обработчик ошибки деления на ноль
try
{
    // Попробуем деление на ноль и выводим результат
    Calculator.Divide(x, 0);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}

Console.WriteLine("\n--- Проверка чисел на простоту ---");

// создаем массив целых чисел
int[] numbersToCheck = { 1, 2, 3, 4, 17, 25, 97 };

// проходимся по массиву проверяем числа
foreach (int num in numbersToCheck)
{
    bool isPrime = Calculator.IsPrime(num);
    Console.WriteLine($"Число {num} является простым? -> {isPrime}");
}

Console.WriteLine("\n--- Дополнительные функции ---");

// Тестирование Power
Console.WriteLine($"\nВозведение в степень: {2} в степени {3} = {Calculator.Power(2, 3)}");
Console.WriteLine($"Возведение в степень: {5} в степени {2} = {Calculator.Power(5, 2)}");

// Тестирование Factorial
try
{
    Console.WriteLine($"\nФакториал {5} = {Calculator.Factorial(5)}");
    Console.WriteLine($"Факториал {0} = {Calculator.Factorial(0)}");
    Console.WriteLine($"Факториал {-1} = {Calculator.Factorial(-1)}"); // Вызовет исключение
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Ошибка при вычислении факториала: {ex.Message}");
}

// Тестирование новых методов
Console.WriteLine("\n--- Новые математические функции ---");
Console.WriteLine($"Площадь круга (радиус=5): {Calculator.CircleArea(5):F2}");
Console.WriteLine($"20°C в Фаренгейтах: {Calculator.CelsiusToFahrenheit(20):F1}°F");
Console.WriteLine($"68°F в Цельсиях: {Calculator.FahrenheitToCelsius(68):F1}°C");
Console.WriteLine($"Гипотенуза (катеты 3 и 4): {Calculator.Hypotenuse(3, 4)}");

// Тестирование SolveQuadratic
Console.WriteLine("\n--- Решение квадратных уравнений ---");

TestQuadraticEquation(1, -3, 2);   // x² - 3x + 2 = 0 -> корни: 1, 2
TestQuadraticEquation(1, -2, 1);   // x² - 2x + 1 = 0 -> корень: 1
TestQuadraticEquation(1, 0, 1);    // x² + 1 = 0 -> нет действительных корней
TestQuadraticEquation(0, 2, -4);   // 2x - 4 = 0 -> корень: 2

void TestQuadraticEquation(double a, double b, double c)
{
    double? x1, x2;
    bool hasRealRoots = Calculator.SolveQuadratic(a, b, c, out x1, out x2);

    Console.WriteLine($"Уравнение: {a}x² + {b}x + {c} = 0");

    if (hasRealRoots)
    {
        if (x1 == x2)
        {
            Console.WriteLine($"  Один корень: x = {x1}");
        }
        else
        {
            Console.WriteLine($"  Два корня: x1 = {x1}, x2 = {x2}");
        }
    }
    else
    {
        Console.WriteLine("  Действительных корней нет");
    }
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();