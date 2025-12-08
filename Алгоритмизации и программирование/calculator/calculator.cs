using System;


class calc
{
    static void Main()
    {
        Console.Write("Введите первое число: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите второе число: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Выберите операцию:");
        Console.WriteLine("+  — Сложение");
        Console.WriteLine("-  — Вычитание");
        Console.WriteLine("*  — Умножение");
        Console.WriteLine("/  — Деление");
        Console.WriteLine("%  — Остаток от деления");
        Console.WriteLine("i  — Инкремент");
        Console.WriteLine("d  — Декремент");

        string operation = Console.ReadLine();
  
        if (operation == "+")
        {
            Console.WriteLine($"Результат: {a} + {b} = {a + b}");
        }
        else if (operation == "-")
        {
            Console.WriteLine($"Результат: {a} - {b} = {a - b}");
        }
        else if (operation == "*")
        {
            Console.WriteLine($"Результат: {a} * {b} = {a * b}");
        }
        else if (operation == "/")
        {
            Console.WriteLine($"Результат: {a} / {b} = {a / b}");
        }
        else if (operation == "%")
        {
            Console.WriteLine($"Результат: {a} % {b} = {a % b}");
        }
        else if (operation == "i")
        {
            a++;
            Console.WriteLine($"Первое число теперь {b}");
            b++;
            Console.WriteLine($"Второе число теперь {b}");
        }
        else if (operation == "d")
        {
            a--;
            Console.WriteLine($"Первое число теперь {b}");
            b--;
            Console.WriteLine($"Второе число теперь {b}");
        }
    }
}
