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
            Console.WriteLine("Поки не зроблено.");
            break;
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
