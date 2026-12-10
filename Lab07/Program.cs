using System;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool running = true;

        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine() ?? "";

            Console.WriteLine();

            switch (choice)
            {
                case "1": ShowAbout(); Pause(); break;
                case "2": RunCostTable(); Pause(); break;
                case "3": RunWorkloadTable(); Pause(); break;
                case "0": running = false; break;
                default: ShowInvalidChoice(); Pause(); break;
            }
        }
    }
    static void ShowMenu()
    {
        Console.WriteLine("=== Автосервіс ===");
        Console.WriteLine();
        Console.WriteLine("1 — Довідка");
        Console.WriteLine("2 — Таблиця вартості ремонту");
        Console.WriteLine("3 — Завантаженість автосервісу");
        Console.WriteLine("0 — Вихід");
        Console.WriteLine();
        Console.Write("Ваш вибір: ");
    }
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Натисніть будь-яку клавішу...");
        Console.ReadKey(true);
        Console.Clear();
    }
    static void ShowInvalidChoice()
    {
        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
    }
    static void ShowAbout()
    {
        Console.WriteLine("=== ДОВІДКА ===");
        Console.WriteLine("Назва проєкту: Автосервіс");
        Console.WriteLine("Головна сутність: заявка на ремонт автомобіля");
        Console.WriteLine();
        Console.WriteLine("Поля заявки:");
        Console.WriteLine("1. Номер заявки — int");
        Console.WriteLine("2. Марка автомобіля — string");
        Console.WriteLine("3. Номерний знак — string");
        Console.WriteLine("4. Вид роботи — string");
        Console.WriteLine("5. Дата приймання — DateTime");
        Console.WriteLine("6. Вартість робіт — decimal");
        Console.WriteLine("7. Вартість запчастин — decimal");
        Console.WriteLine("8. Статус заявки — string");
        Console.WriteLine();
        Console.WriteLine("Підсумкова величина: загальна вартість робіт.");
    }
    static double CalculateCost(double hours, double rate, double parts)
    {
        return hours * rate + parts;
    }
    static void RunCostTable()
    {
        double start = ReadDouble("Введіть початок проміжку: ", 0.1, 99.9);
        double end = ReadDouble("Введіть кінець проміжку: ", start + 0.1, 100);
        double step = ReadDouble("Введіть крок: ", 0.1, end - start);

        ShowCostTable(start, end, step);
    }
    static void ShowCostTable(double start, double end, double step)
    {
        double hourlyRate = 500;

        Console.WriteLine();
        Console.WriteLine("=== ВАРТІСТЬ РЕМОНТУ ===");
        Console.WriteLine($"Вартість однієї години: {hourlyRate} грн");
        Console.WriteLine();

        Console.WriteLine($"{"Години",10}{"Вартість",15}");

        for (double x = start; x <= end + 1e-9; x += step)
        {
            double price = CalculateCost(x, hourlyRate, 0);
            Console.WriteLine($"{x,10:F2}{price,15:F2}");
        }
    }
    static void RunWorkloadTable()
    {
        int rows = ReadInt("Введіть кількість місяців (1-12):  ", 1, 12);
        int cols = ReadInt("Введіть кількість видів робіт (1-3): ", 1, 3);

        ShowWorkloadTable(rows, cols);
    }
    static void ShowWorkloadTable(int rows, int cols)
    {
        string[] months =
        {
            "Січень", "Лютий", "Березень", "Квітень",
            "Травень", "Червень", "Липень", "Серпень",
            "Вересень", "Жовтень", "Листопад", "Грудень"
        };

        string[] works =
        {
            "Заміна масла",
            "Ремонт двигуна",
            "Заміна гальм"
        };

        double[] columnTotals = new double[3];

        double total = 0;

        Console.WriteLine();
        Console.WriteLine("=== ЗАВАНТАЖЕНІСТЬ АВТОСЕРВІСУ ===");
        Console.WriteLine();

        Console.Write($"{ "Місяць",-15}");

        for (int col = 0; col < cols; col++)
        {
            Console.Write($"{works[col],20}");
        }

        Console.WriteLine($"{ "Разом",15}");

        for (int row = 0; row < rows; row++)
        {
            double rowTotal = 0;

            Console.Write($"{months[row],-15}");

            for (int col = 0; col < cols; col++)
            {
                double value = (row + 1) * (col + 1) * 250.50;

                Console.Write($"{value,20:F2}");

                rowTotal += value;
                columnTotals[col] += value;
            }

            Console.WriteLine($"{rowTotal,15:F2}");

            total += rowTotal;
        }

        Console.WriteLine();
        Console.Write($"{ "Разом",-15}");

        for (int col = 0; col < cols; col++)
        {
            Console.Write($"{columnTotals[col],20:F2}");
        }

        Console.WriteLine($"{total,15:F2}");
    }
    static double ReadDouble(string prompt, double min, double max)
    {
        double value;

        while (true)
        {
            Console.Write(prompt);

            if (double.TryParse(Console.ReadLine(), out value))
            {
                if (value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Число має бути від {min} до {max}.");
            }
            else
            {
                Console.WriteLine("Помилка! Введіть число.");
            }
        }
    }
    static int ReadInt(string prompt, int min, int max)
    {
        int value;

        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out value))
            {
                if (value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Число має бути від {min} до {max}.");
            }
            else
            {
                Console.WriteLine("Помилка! Введіть ціле число.");
            }
        }
    }
}