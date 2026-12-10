using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
bool running = true;
while (running)
{
    Console.WriteLine("=== Фітнес-клуб ===");
    Console.WriteLine("1 — довідка");
    Console.WriteLine("2 — таблиця вартості абонемента");
    Console.WriteLine("3 — звіт за типами та місяцями");
    Console.WriteLine("0 — вихід");
    Console.Write("Ваш вибір: ");
    string choice = Console.ReadLine();
    if (choice == null) break;

    switch (choice)
    {
        case "1":
            Console.WriteLine("Сутність: абонемент.");
            Console.WriteLine("int — номер");
            Console.WriteLine("string — прізвище клієнта");
            Console.WriteLine("int — код типу абонемента");
            Console.WriteLine("DateTime — дата початку");
            Console.WriteLine("int — кількість місяців");
            Console.WriteLine("double — ціна");
            Console.WriteLine("bool — чи активний");
            Console.WriteLine("Підсумок: абонементи, що завершуються протягом тижня.");
            break;
        case "2":
        {
            // Тариф — 600 грн за місяць; проміжок від 0,5 до 6 місяців.
            Console.Write("Крок (місяці, наприклад 0,5): ");
            string input = Console.ReadLine();
            if (input == null ||
                !double.TryParse(input.Replace(',', '.'),
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double step) ||
                double.IsNaN(step) || double.IsInfinity(step) ||
                step < 0.01 || step > 0.75)
            {
                Console.WriteLine("Помилка: крок має бути від 0,01 до 0,75.");
                break;
            }
            Console.WriteLine($"{"Місяці",10}{"Ціна, грн",14}");
            for (double x = 0.5; x <= 6.0 + 1e-9; x += step)
            {
                double price = 600 * x;
                Console.WriteLine($"{x,10:F2}{price,14:F2}");
            }
            break;
        }
        case "3":
            Console.WriteLine("Поки не зроблено.");
            break;
        case "0":
            running = false;
            Console.WriteLine("До побачення!");
            break;
        default:
            Console.WriteLine("Немає такого пункту.");
            break;
    }
    if (running)
    {
        Console.WriteLine("Натисніть будь-яку клавішу...");
        if (!Console.IsInputRedirected)
        {
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
