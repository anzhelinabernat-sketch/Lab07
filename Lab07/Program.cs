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
                    Pause();
                    break;

                case "2":
                    Pause();
                    break;

                case "3":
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
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Натисніть будь-яку клавішу...");
        Console.ReadKey(true);
        Console.Clear();
    }
}