using System;

class Program
{
    static void Main()
    {
        double[] values = new double[100];
        int count = 0;

        int choice = -1;

        while (choice != 0)
        {
            ShowMenu();

            Console.Write("Ваш вибір: ");
            int.TryParse(Console.ReadLine(), out choice);

            switch (choice)
            {
                case 1:
                    ShowAbout();
                    break;

                case 2:
                    double start;
                    double end;
                    double step;

                    Console.Write("Початкова кількість годин: ");
                    while (!double.TryParse(Console.ReadLine(), out start))
                    {
                        Console.Write("Введіть число: ");
                    }

                    Console.Write("Кінцева кількість годин: ");
                    while (!double.TryParse(Console.ReadLine(), out end))
                    {
                        Console.Write("Введіть число: ");
                    }

                    Console.Write("Крок: ");
                    while (!double.TryParse(Console.ReadLine(), out step) || step <= 0)
                    {
                        Console.Write("Введіть додатне число: ");
                    }

                    ShowCostTable(start, end, step);
                    break;

                case 3:
                    int rows;
                    int cols;

                    Console.Write("Кількість місяців (1-12): ");
                    while (!int.TryParse(Console.ReadLine(), out rows) || rows < 1 || rows > 12)
                    {
                        Console.Write("Введіть число від 1 до 12: ");
                    }

                    Console.Write("Кількість видів робіт (1-3): ");
                    while (!int.TryParse(Console.ReadLine(), out cols) || cols < 1 || cols > 3)
                    {
                        Console.Write("Введіть число від 1 до 3: ");
                    }

                    ShowWorkloadTable(rows, cols);
                    break;

                case 4:
                    double newValue;

                    Console.Write("Введіть вартість ремонту: ");
                    while (!double.TryParse(Console.ReadLine(), out newValue) || newValue < 0)
                    {
                        Console.Write("Введіть невід'ємне число: ");
                    }

                    AddValue(values, ref count, newValue, 100);
                    break;

                case 5:
                    if (count == 0)
                    {
                        Console.WriteLine("Масив порожній.");
                    }
                    else
                    {
                        ShowValues(values, count);

                        int index;

                        Console.Write("Введіть номер елемента для видалення: ");
                        while (!int.TryParse(Console.ReadLine(), out index))
                        {
                            Console.Write("Введіть ціле число: ");
                        }

                        RemoveAt(values, ref count, index - 1);
                    }
                    break;

                case 6:
                    ShowStatistics(values, count);
                    break;

                case 7:
                    ShowValues(values, count);
                    break;

                case 8:
                    Demonstration();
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

    static void ShowMenu()
    {
        Console.WriteLine("===== АВТОСЕРВІС =====");
        Console.WriteLine("1. Довідка");
        Console.WriteLine("2. Таблиця вартості ремонту");
        Console.WriteLine("3. Завантаженість автосервісу");
        Console.WriteLine("4. Додати значення");
        Console.WriteLine("5. Видалити за номером");
        Console.WriteLine("6. Показати статистику");
        Console.WriteLine("7. Показати всі значення");
        Console.WriteLine("8. Дослід передавання параметрів");
        Console.WriteLine("0. Вихід");
    }

    static void ShowAbout()
    {
        Console.WriteLine("Програма для обліку роботи автосервісу.");
        Console.WriteLine("Дозволяє переглядати таблиці та працювати з вартістю ремонтів.");
    }

    static double CalculateCost(double hours, double rate, double parts)
    {
        return hours * rate + parts;
    }

    static void ShowCostTable(double start, double end, double step)
    {
        Console.WriteLine("Години\tВартість");

        for (double hours = start; hours <= end; hours += step)
        {
            double cost = CalculateCost(hours, 500, 0);
            Console.WriteLine($"{hours}\t{cost}");
        }
    }

    static void ShowWorkloadTable(int rows, int cols)
    {
        string[] works = { "Діагностика", "Ремонт", "Обслуговування" };

        Console.Write("Місяць\t");

        for (int j = 0; j < cols; j++)
        {
            Console.Write(works[j] + "\t");
        }

        Console.WriteLine();

        for (int i = 0; i < rows; i++)
        {
            Console.Write((i + 1) + "\t");

            for (int j = 0; j < cols; j++)
            {
                Console.Write((i + 1) * (j + 2) + "\t");
            }

            Console.WriteLine();
        }
    }
    static void AddValue(double[] values, ref int count, double newValue, int capacity)
    {
        if (count == capacity)
        {
            Console.WriteLine("Місця більше немає.");
            return;
        }

        values[count] = newValue;
        count++;

        Console.WriteLine("Значення додано.");
    }
    static void ShowValues(double[] values, int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Масив порожній.");
            return;
        }

        Console.WriteLine("Номер\tВартість");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{i + 1}\t{values[i]}");
        }
    }
    static void FindMax(double[] values, int count, out double max, out int number)
    {
        max = 0;
        number = 0;

        if (count == 0)
        {
            return;
        }

        max = values[0];
        number = 1;

        for (int i = 1; i < count; i++)
        {
            if (values[i] > max)
            {
                max = values[i];
                number = i + 1;
            }
        }
    }
    static void Statistics(double[] values, int count, out double sum, out double average)
    {
        sum = 0;
        average = 0;

        for (int i = 0; i < count; i++)
        {
            sum += values[i];
        }

        if (count > 0)
        {
            average = sum / count;
        }
    }
    static void RemoveAt(double[] values, ref int count, int index)
    {
        if (index < 0 || index >= count)
        {
            Console.WriteLine("Неправильний номер.");
            return;
        }

        for (int i = index; i < count - 1; i++)
        {
            values[i] = values[i + 1];
        }

        count--;

        Console.WriteLine("Значення видалено.");
    }
    static void ChangeInt(int value)
    {
        value = value + 100;
    }
    static void ChangeArray(double[] values)
    {
        values[0] = values[0] + 100;
    }

    static void Demonstration()
    {
        int price = 50;
        double[] prices = { 50 };

        Console.WriteLine("До виклику методів:");
        Console.WriteLine("Значення int: " + price);
        Console.WriteLine("Елемент масиву: " + prices[0]);

        ChangeInt(price);
        ChangeArray(prices);

        Console.WriteLine("Після виклику методів:");
        Console.WriteLine("Значення int: " + price);
        Console.WriteLine("Елемент масиву: " + prices[0]);
    }
    static void ShowStatistics(double[] values, int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Масив порожній. Статистику обчислити неможливо.");
            return;
        }

        Statistics(values, count, out double sum, out double average);
        FindMax(values, count, out double max, out int number);

        Console.WriteLine("Кількість значень: " + count);
        Console.WriteLine("Сума: " + sum);
        Console.WriteLine("Середнє значення: " + average);
        Console.WriteLine("Найбільше значення: " + max);
        Console.WriteLine("Його номер: " + number);
    }
}