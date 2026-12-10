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
                case "2":  Pause(); break;
                case "3":  Pause(); break;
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
    
}