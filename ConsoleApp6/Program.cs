using System;

class Program
{
    // Функцiя f(x) = x^3 - 2*x - 5
    static double f(double x)
    {
        return Math.Pow(x, 3) - 2 * x - 5;
    }

    // Перша похiдна f'(x) - обчислюється чисельно
    static double fp(double x)
    {
        double D = 0.0001;
        return (f(x + D) - f(x)) / D;
    }

    // Друга похiдна f''(x) - обчислюється чисельно
    static double f2p(double x)
    {
        double D = 0.0001;
        return (f(x + D) + f(x - D) - 2 * f(x)) / (D * D);
    }

    // Метод дiлення навпiл (дихотомiї)
    static void BisectionMethod(double a, double b, double Eps, int Kmax)
    {
        int Lich = 0;

        Console.WriteLine("\n=== Метод дiлення навпiл (дихотомiї) ===\n");

        if (f(a) * f(b) > 0)
        {
            Console.WriteLine("ПОМИЛКА: На iнтервалi [{0}, {1}] немає кореня або їх парна кiлькiсть!", a, b);
            Console.WriteLine("f(a) = {0:F6}, f(b) = {1:F6}", f(a), f(b));
            return;
        }

        if (Math.Abs(f(a)) < Eps)
        {
            Console.WriteLine("Корiнь знайдено на лiвiй межi: x = {0:F10}", a);
            Console.WriteLine("f(x) = {0:E}", f(a));
            Console.WriteLine("Кiлькiсть iтерацiй: {0}", Lich);
            return;
        }

        if (Math.Abs(f(b)) < Eps)
        {
            Console.WriteLine("Корiнь знайдено на правiй межi: x = {0:F10}", b);
            Console.WriteLine("f(x) = {0:E}", f(b));
            Console.WriteLine("Кiлькiсть iтерацiй: {0}", Lich);
            return;
        }

        double c = 0;
        while (Math.Abs(b - a) > Eps && Lich < Kmax)
        {
            c = 0.5 * (a + b);
            Lich++;

            Console.WriteLine("iтерацiя {0}: a = {1:F6}, b = {2:F6}, c = {3:F10}, f(c) = {4:E}",
                Lich, a, b, c, f(c));

            if (Math.Abs(f(c)) < Eps)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("Корiнь знайдено!");
                Console.WriteLine("========================================");
                Console.WriteLine("Значення кореня: x = {0:F10}", c);
                Console.WriteLine("Перевiрка: f(x) = {0:E}", f(c));
                Console.WriteLine("Кiлькiсть iтерацiй: {0}", Lich);
                Console.WriteLine("Довжина iнтервалу: {0:E}", Math.Abs(b - a));
                return;
            }

            if (f(a) * f(c) < 0)
                b = c;
            else
                a = c;
        }

        Console.WriteLine("\n========================================");
        if (Lich >= Kmax)
        {
            Console.WriteLine("Досягнуто максимальну кiлькiсть iтерацiй ({0})", Kmax);
        }
        else
        {
            Console.WriteLine("Корiнь знайдено з заданою точнiстю!");
        }
        Console.WriteLine("========================================");
        Console.WriteLine("Значення кореня: x = {0:F10}", (a + b) / 2);
        Console.WriteLine("Перевiрка: f(x) = {0:E}", f((a + b) / 2));
        Console.WriteLine("Кiлькiсть iтерацiй: {0}", Lich);
        Console.WriteLine("Довжина iнтервалу: {0:E}", Math.Abs(b - a));
    }

    // Метод Ньютона (дотичних)
    static void NewtonMethod(double a, double b, double Eps, int Kmax)
    {
        Console.WriteLine("\n=== Метод Ньютона (дотичних) ===\n");

        double x = b;

        // Вибiр початкового наближення
        if (f(x) * f2p(x) < 0)
        {
            x = a;
        }

        // Перевiрка умови збiжностi
        if (!(f(x) * f2p(x) > 0))
        {
            Console.WriteLine("ПОПЕРЕДЖЕННЯ: Для заданого рiвняння збiжнiсть методу Ньютона не гарантується!");
            Console.WriteLine("Спроба продовження обчислень...\n");
        }
        else
        {
            Console.WriteLine("Умова збiжностi виконується: f(x) * f''(x) > 0");
            Console.WriteLine("Початкове наближення: x0 = {0:F10}\n", x);
        }

        bool rootFound = false;

        for (int i = 1; i <= Kmax; i++)
        {
            double derivative = fp(x);

            if (Math.Abs(derivative) < 1e-12)
            {
                Console.WriteLine("\nПохiдна занадто мала на iтерацiї {0}. Метод не може продовжуватись.", i);
                return;
            }

            double Dx = f(x) / derivative;
            x = x - Dx;

            Console.WriteLine("iтерацiя {0}: x = {1:F10}, |Dx| = {2:E}, f(x) = {3:E}",
                i, x, Math.Abs(Dx), f(x));

            if (Math.Abs(Dx) < Eps)
            {
                rootFound = true;
                Console.WriteLine("\n========================================");
                Console.WriteLine("Корiнь знайдено!");
                Console.WriteLine("========================================");
                Console.WriteLine("Значення кореня: x = {0:F10}", x);
                Console.WriteLine("Перевiрка: f(x) = {0:E}", f(x));
                Console.WriteLine("Кiлькiсть iтерацiй: {0}", i);
                Console.WriteLine("Досягнута точнiсть: {0:E}", Math.Abs(Dx));
                break;
            }
        }

        if (!rootFound)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("За задану кiлькiсть iтерацiй ({0}) корiнь з точнiстю {1:E} не знайдено.", Kmax, Eps);
            Console.WriteLine("========================================");
            Console.WriteLine("Останнє наближення: x = {0:F10}", x);
            Console.WriteLine("Значення функцiї: f(x) = {0:E}", f(x));
        }
    }

    // Пошук iнтервалу локалiзацiї коренiв методом табулювання
    static void FindRootIntervals(double xStart, double xEnd, double step, out double a, out double b)
    {
        Console.WriteLine("\n=== Пошук iнтервалу локалiзацiї кореня методом табулювання ===\n");
        Console.WriteLine("Дiапазон: [{0}, {1}], крок табулювання: {2}\n", xStart, xEnd, step);
        Console.WriteLine("{0,-15} {1,-20}", "x", "f(x)");
        Console.WriteLine(new string('-', 35));

        a = double.NaN;
        b = double.NaN;
        bool foundInterval = false;

        double x1 = xStart;
        double f1 = f(x1);

        Console.WriteLine("{0,-15:F6} {1,-20:E}", x1, f1);

        for (double x2 = xStart + step; x2 <= xEnd; x2 += step)
        {
            double f2 = f(x2);
            Console.WriteLine("{0,-15:F6} {1,-20:E}", x2, f2);

            // Перевiрка змiни знаку
            if (f1 * f2 < 0)
            {
                a = x1;
                b = x2;
                foundInterval = true;
                Console.WriteLine("\n>>> Знайдено iнтервал змiни знаку: [{0:F6}, {1:F6}]", a, b);
                Console.WriteLine(">>> f({0:F6}) = {1:E}", a, f(a));
                Console.WriteLine(">>> f({0:F6}) = {1:E}\n", b, f(b));
                break;
            }

            x1 = x2;
            f1 = f2;
        }

        if (!foundInterval)
        {
            Console.WriteLine("\niнтервал локалiзацiї кореня не знайдено!");
            Console.WriteLine("Спробуйте змiнити дiапазон або крок табулювання.");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("========================================");
        Console.WriteLine("  РОЗВ'ЯЗАННЯ НЕЛiНiЙНИХ РiВНЯНЬ");
        Console.WriteLine("========================================");
        Console.WriteLine("Рiвняння: f(x) = x^3 - 2*x - 5 = 0\n");

        // Вибiр режиму введення iнтервалу
        Console.WriteLine("Оберiть спосiб визначення iнтервалу:");
        Console.WriteLine("1 - Ввести iнтервал вручну");
        Console.WriteLine("2 - Автоматичний пошук методом табулювання");
        Console.Write("Ваш вибiр (1 або 2): ");
        string intervalChoice = Console.ReadLine();

        double a = 0, b = 0;

        if (intervalChoice == "2")
        {
            // Автоматичний пошук iнтервалу
            Console.Write("\nВведiть початок дiапазону пошуку: ");
            double xStart = double.Parse(Console.ReadLine());

            Console.Write("Введiть кiнець дiапазону пошуку: ");
            double xEnd = double.Parse(Console.ReadLine());

            Console.Write("Введiть крок табулювання: ");
            double step = double.Parse(Console.ReadLine());

            FindRootIntervals(xStart, xEnd, step, out a, out b);

            if (double.IsNaN(a) || double.IsNaN(b))
            {
                Console.WriteLine("\nПрограма завершена.");
                Console.ReadLine();
                return;
            }
        }
        else
        {
            // Ручне введення iнтервалу
            Console.Write("\nВведiть лiву межу iнтервалу a: ");
            a = double.Parse(Console.ReadLine());

            Console.Write("Введiть праву межу iнтервалу b: ");
            b = double.Parse(Console.ReadLine());

            Console.WriteLine("\nПеревiрка наявностi кореня на iнтервалi [{0}, {1}]:", a, b);
            Console.WriteLine("f(a) = {0:E}, f(b) = {1:E}", f(a), f(b));

            if (f(a) * f(b) >= 0)
            {
                Console.WriteLine("ПОПЕРЕДЖЕННЯ: На цьому iнтервалi може не бути кореня або їх парна кiлькiсть!");
            }
            else
            {
                Console.WriteLine("На iнтервалi є хоча б один корiнь (змiна знаку функцiї).");
            }
        }

        // Введення спiльних параметрiв
        Console.Write("\nВведiть точнiсть обчислення Eps: ");
        double Eps = double.Parse(Console.ReadLine());

        Console.Write("Введiть максимальну кiлькiсть iтерацiй Kmax: ");
        int Kmax = int.Parse(Console.ReadLine());

        // Вибiр методу
        Console.WriteLine("\n========================================");
        Console.WriteLine("Оберiть метод розв'язання:");
        Console.WriteLine("1 - Метод дiлення навпiл (дихотомiї)");
        Console.WriteLine("2 - Метод Ньютона (дотичних)");
        Console.WriteLine("3 - Виконати обидва методи для порiвняння");
        Console.Write("Ваш вибiр (1, 2 або 3): ");
        string choice = Console.ReadLine();

        Console.WriteLine("\n========================================");
        Console.WriteLine("Початковi данi:");
        Console.WriteLine("iнтервал: [{0}, {1}]", a, b);
        Console.WriteLine("Точнiсть: {0:E}", Eps);
        Console.WriteLine("Максимум iтерацiй: {0}", Kmax);
        Console.WriteLine("========================================");

        // Виконання обраного методу
        switch (choice)
        {
            case "1":
                BisectionMethod(a, b, Eps, Kmax);
                break;
            case "2":
                NewtonMethod(a, b, Eps, Kmax);
                break;
            case "3":
                BisectionMethod(a, b, Eps, Kmax);
                NewtonMethod(a, b, Eps, Kmax);
                break;
            default:
                Console.WriteLine("Невiрний вибiр!");
                break;
        }

        Console.WriteLine("\n========================================");
        Console.WriteLine("Натиснiть Enter для завершення...");
        Console.ReadLine();
    }
}
