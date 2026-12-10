using System;

class Program
{
    static void Main()
    {
        const int Capacity = 100;

        int[] ids = new int[Capacity];
        string[] brands = new string[Capacity];
        string[] plates = new string[Capacity];
        string[] works = new string[Capacity];
        DateTime[] dates = new DateTime[Capacity];
        decimal[] laborCosts = new decimal[Capacity];
        decimal[] partsCosts = new decimal[Capacity];
        string[] statuses = new string[Capacity];

        int count = 0;
        int nextId = 1;

        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("===== АВТОСЕРВІС =====");
            Console.WriteLine("1. Показати всі замовлення");
            Console.WriteLine("2. Додати замовлення");
            Console.WriteLine("3. Заповнити готовими записами");
            Console.WriteLine("4. Показати підсумок за місяць");
            Console.WriteLine("0. Вихід");

            Console.Write("Ваш вибір: ");

            while (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.Write("Введіть номер пункту: ");
            }

            switch (choice)
            {
                case 1:
                    ShowOrders(ids, brands, plates, works, dates,
                        laborCosts, partsCosts, statuses, count);
                    break;

                case 2:
                    AddOrder(ids, brands, plates, works, dates,
                        laborCosts, partsCosts, statuses,
                        ref count, ref nextId, Capacity);
                    break;

                case 3:
                    FillOrders(ids, brands, plates, works, dates,
                        laborCosts, partsCosts, statuses,
                        ref count, ref nextId, Capacity);
                    break;

                case 4:
                    int month = ReadInt("Введіть номер місяця (1-12): ", 1, 12);
                    int year = ReadInt("Введіть рік: ", 2000, 2100);

                    ShowMonthlySummary(works, dates, laborCosts,
                        count, month, year);
                    break;

                case 0:
                    Console.WriteLine("Завершення програми.");
                    break;

                default:
                    Console.WriteLine("Неправильний пункт меню.");
                    break;
            }

            if (choice != 0)
            {
                Console.WriteLine();
                Console.WriteLine("Натисніть будь-яку клавішу...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
    static string ReadText(string prompt)
    {
        string value;

        do
        {
            Console.Write(prompt);
            value = Console.ReadLine().Trim();

            if (value == "")
            {
                Console.WriteLine("Поле не може бути порожнім.");
            }

        } while (value == "");

        return value;
    }
    static int ReadInt(string prompt, int min, int max)
    {
        int value;

        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Введіть число від {min} до {max}.");
        }
    }
    static decimal ReadDecimal(string prompt, decimal min, decimal max)
    {
        decimal value;

        while (true)
        {
            Console.Write(prompt);

            if (decimal.TryParse(Console.ReadLine(), out value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Введіть число від {min} до {max}.");
        }
    }
    static DateTime ReadDate(string prompt)
    {
        DateTime value;

        while (true)
        {
            Console.Write(prompt);

            if (DateTime.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }

            Console.WriteLine("Введіть правильну дату.");
        }
    }
    static void AddOrder(
        int[] ids,
        string[] brands,
        string[] plates,
        string[] works,
        DateTime[] dates,
        decimal[] laborCosts,
        decimal[] partsCosts,
        string[] statuses,
        ref int count,
        ref int nextId,
        int capacity)
    {
        if (count == capacity)
        {
            Console.WriteLine("Сховище заповнене.");
            return;
        }

        string brand = ReadText("Марка автомобіля: ");
        string plate = ReadText("Державний номер: ");
        string work = ReadText("Вид робіт: ");
        DateTime date = ReadDate("Дата приймання: ");
        decimal labor = ReadDecimal("Вартість робіт: ", 0, 1000000);
        decimal parts = ReadDecimal("Вартість запчастин: ", 0, 1000000);

        Console.WriteLine("Статус:");
        Console.WriteLine("1. В роботі");
        Console.WriteLine("2. Виконано");

        int statusChoice = ReadInt("Ваш вибір: ", 1, 2);

        string status;

        if (statusChoice == 1)
        {
            status = "В роботі";
        }
        else
        {
            status = "Виконано";
        }

        ids[count] = nextId;
        brands[count] = brand;
        plates[count] = plate;
        works[count] = work;
        dates[count] = date;
        laborCosts[count] = labor;
        partsCosts[count] = parts;
        statuses[count] = status;

        count++;
        nextId++;

        Console.WriteLine($"Замовлення №{ids[count - 1]} додано.");
    }
    static void ShowOrders(
        int[] ids,
        string[] brands,
        string[] plates,
        string[] works,
        DateTime[] dates,
        decimal[] laborCosts,
        decimal[] partsCosts,
        string[] statuses,
        int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Замовлень поки немає.");
            return;
        }

        Console.WriteLine(
            $"{"№",4}{"Марка",-14}{"Номер",-13}{"Вид робіт",-22}" +
            $"{"Дата",-13}{"Роботи",12}{"Запчастини",13}{"Статус",14}");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(
                $"{ids[i],4}{brands[i],-14}{plates[i],-13}" +
                $"{works[i],-22}{dates[i].ToString("dd.MM.yyyy"),-13}" +
                $"{laborCosts[i],12}{partsCosts[i],13}{statuses[i],14}");
        }

        Console.WriteLine();
        Console.WriteLine($"Кількість замовлень: {count}");
    }
    static void FillOrders(
        int[] ids,
        string[] brands,
        string[] plates,
        string[] works,
        DateTime[] dates,
        decimal[] laborCosts,
        decimal[] partsCosts,
        string[] statuses,
        ref int count,
        ref int nextId,
        int capacity)
    {
        if (count + 6 > capacity)
        {
            Console.WriteLine("Недостатньо місця для записів.");
            return;
        }

        string[] sampleBrands =
        {
            "Toyota",
            "BMW",
            "Volkswagen",
            "Toyota",
            "BMW",
            "Volkswagen"
        };

        string[] samplePlates =
        {
            "AO1234BC",
            "AO5678CD",
            "AO9012EF",
            "AO3456GH",
            "AO7890JK",
            "AO1122LM"
        };

        string[] sampleWorks =
        {
            "Заміна масла",
            "Ремонт двигуна",
            "Заміна гальм",
            "Ремонт двигуна",
            "Заміна масла",
            "Заміна гальм"
        };

        DateTime[] sampleDates =
        {
            new DateTime(2026, 12, 1),
            new DateTime(2026, 12, 3),
            new DateTime(2026, 12, 5),
            new DateTime(2026, 12, 8),
            new DateTime(2026, 12, 10),
            new DateTime(2026, 12, 12)
        };

        decimal[] sampleLabor =
        {
            500, 3000, 1200, 2500, 600, 1500
        };

        decimal[] sampleParts =
        {
            800, 4500, 2000, 3000, 900, 1800
        };

        string[] sampleStatuses =
        {
            "Виконано",
            "В роботі",
            "Виконано",
            "В роботі",
            "Виконано",
            "Виконано"
        };

        for (int i = 0; i < 6; i++)
        {
            ids[count] = nextId;
            brands[count] = sampleBrands[i];
            plates[count] = samplePlates[i];
            works[count] = sampleWorks[i];
            dates[count] = sampleDates[i];
            laborCosts[count] = sampleLabor[i];
            partsCosts[count] = sampleParts[i];
            statuses[count] = sampleStatuses[i];

            count++;
            nextId++;
        }

        Console.WriteLine("Додано 6 готових замовлень.");
    }
    static decimal CalculateMonthlyTotal(
        string[] works,
        DateTime[] dates,
        decimal[] laborCosts,
        int count,
        string work,
        int month,
        int year)
    {
        decimal total = 0;

        for (int i = 0; i < count; i++)
        {
            if (works[i] == work &&
                dates[i].Month == month &&
                dates[i].Year == year)
            {
                total += laborCosts[i];
            }
        }

        return total;
    }
    static void ShowMonthlySummary(
        string[] works,
        DateTime[] dates,
        decimal[] laborCosts,
        int count,
        int month,
        int year)
    {
        if (count == 0)
        {
            Console.WriteLine("Замовлень поки немає.");
            return;
        }

        string[] workTypes =
        {
            "Заміна масла",
            "Ремонт двигуна",
            "Заміна гальм"
        };

        Console.WriteLine($"Підсумок за {month}.{year}");
        Console.WriteLine("Вид робіт\tСума");

        for (int i = 0; i < workTypes.Length; i++)
        {
            decimal total = CalculateMonthlyTotal(
                works, dates, laborCosts, count,
                workTypes[i], month, year);

            Console.WriteLine($"{workTypes[i]}\t{total}");
        }
    }
}