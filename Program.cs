using System;

class Program
{
    static void Main()
    {

        Console.WriteLine(" ЗАДАНИЕ 1 ");

        Console.Write("Введите значение x: ");
        int x = int.Parse(Console.ReadLine());

        Console.Write("Введите значение y: ");
        int y = int.Parse(Console.ReadLine());

        // Вычисляем (x + y) / 2
        // Используем приведение к double для вещественного деления
        double result1 = (double)(x + y) / 2;
        Console.WriteLine($"Результат = {result1}");

        // Показываем разницу между целочисленным и вещественным делением
        int intResult1 = (x + y) / 2;
        Console.WriteLine($"Целочисленное деление дало бы: {intResult1}");
        Console.WriteLine();


        Console.WriteLine(" ЗАДАНИЕ 2");

        Console.Write("Введите значение a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введите значение b: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Введите значение c: ");
        int c = int.Parse(Console.ReadLine());

        // Вычисляем (a * b) / 3 + c
        // Сначала умножаем a * b, потом делим на 3, затем прибавляем c
        double result2 = (double)(a * b) / 3 + c;
        Console.WriteLine($"Результат = {result2}");

        // Показываем целочисленный вариант для сравнения
        int intResult2 = (a * b) / 3 + c;
        Console.WriteLine($"Целочисленное деление дало бы: {intResult2}");
        Console.WriteLine();


        Console.WriteLine(" ЗАДАНИЕ 3 ");

        Console.Write("Введите значение a: ");
        int a3 = int.Parse(Console.ReadLine());

        Console.Write("Введите значение b: ");
        int b3 = int.Parse(Console.ReadLine());

        Console.Write("Введите значение c: ");
        int c3 = int.Parse(Console.ReadLine());

        Console.Write("Введите значение d: ");
        int d3 = int.Parse(Console.ReadLine());

        // Вычисляем: ((a * b) / 2 + c * d) / 3
        // Сначала a * b, потом делим на 2, затем c * d, суммируем, и делим на 3
        double result3 = ((double)(a3 * b3) / 2 + (double)(c3 * d3)) / 3;
        Console.WriteLine($"Результат = {result3}");

        // Для сравнения - целочисленный вариант
        int intResult3 = ((a3 * b3) / 2 + c3 * d3) / 3;
        Console.WriteLine($"Целочисленное деление дало бы: {intResult3}");
    }
}
