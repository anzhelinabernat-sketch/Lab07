using System;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        bool running = true;

        while (running)
        {
            Console.WriteLine("=== Автосервіс ===");
            Console.WriteLine();
            Console.WriteLine("1 — Довідка");
            Console.WriteLine("2 — Таблиця вартості ремонту");
            Console.WriteLine("3 — Завантаженість автосервісу");
            Console.WriteLine("0 — Вихід");
            Console.WriteLine();
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine() ?? "";

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowAbout();
                    Pause();
                    break;

                case "2":
                    ShowCostTable();
                    Pause();
                    break;

                case "3":
                    ShowWorkloadTable();
                    Pause();
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("До побачення!");
                    break;

                default:
                    Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                    Pause();
                    break;
            }
        }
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
        Console.WriteLine("Допустимі марки: Toyota, BMW, Volkswagen");
        Console.WriteLine("Види робіт: заміна масла, ремонт двигуна, заміна гальм");
        Console.WriteLine("Статуси: Виконано, В роботі");

        Console.WriteLine();
        Console.WriteLine("Підсумкова величина: загальна вартість робіт");
        Console.WriteLine("за кожним видом робіт протягом місяця.");
    }
    static void ShowCostTable()
    {
        double from = 0.5;
        double to = 4.0;
        double step = 0.5;

        double hourlyRate = 500;

        Console.WriteLine("=== ВАРТІСТЬ РЕМОНТУ ===");
        Console.WriteLine("Вартість однієї години роботи: 500 грн");
        Console.WriteLine();

        Console.WriteLine($"{"Години",10}{"Вартість",15}");

        for (double x = from; x <= to + 1e-9; x += step)
        {
            double price = x * hourlyRate;

            Console.WriteLine($"{x,10:F2}{price,15:F2}");
        }
    }
    static void ShowWorkloadTable()
    {
        int rows;
        int cols;

        Console.WriteLine("=== ЗАВАНТАЖЕНІСТЬ АВТОСЕРВІСУ ===");
        Console.WriteLine();

        Console.Write("Введіть кількість місяців (1-12): ");

        if (!int.TryParse(Console.ReadLine(), out rows) || rows <= 0 || rows > 12)
        {
            Console.WriteLine("Помилка! Кількість місяців має бути від 1 до 12.");
            return;
        }

        Console.Write("Введіть кількість видів робіт (1-3): ");

        if (!int.TryParse(Console.ReadLine(), out cols) || cols <= 0 || cols > 3)
        {
            Console.WriteLine("Помилка! Кількість видів робіт має бути від 1 до 3.");
            return;
        }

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
        Console.WriteLine("Вартість робіт за місяцями (грн):");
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
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Натисніть будь-яку клавішу...");
        Console.ReadKey(true);
        Console.Clear();
    }
}