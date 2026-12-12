using System;
using System.Globalization;
using System.Text;

namespace TechRepairService
{
    internal class Program
    {
        const int Capacity = 100;

        static int[] ids = new int[Capacity];
        static string[] clients = new string[Capacity];
        static string[] devices = new string[Capacity];
        static DateTime[] acceptedDates = new DateTime[Capacity];
        static double[] costs = new double[Capacity];
        static int[] statusIds = new int[Capacity];

        static int count = 0;
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== СЕРВІС РЕМОНТУ ТЕХНІКИ ===");
                Console.WriteLine("1. Показати всі заявки");
                Console.WriteLine("2. Додати нову заявку");
                Console.WriteLine("3. Заповнити тестовими даними (6 записів)");
                Console.WriteLine("0. Вихід");

                int choice = ReadInt("Оберіть пункт меню: ", 0, 3);
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        ShowAllRequests();
                        break;
                    case 2:
                        AddRequest();
                        break;
                    case 3:
                        SeedData();
                        break;
                    case 0:
                        isRunning = false;
                        Console.WriteLine("Роботу завершено.");
                        break;
                }
            }
        }

        static void AddRequest()
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            string client = ReadText("Клієнт (ПІБ): ");
            string device = ReadText("Пристрій та модель: ");
            DateTime date = ReadDate("Дата прийому (дд.мм.рррр): ");
            double cost = ReadDouble("Вартість ремонту (грн): ", 0, 100000);
            int status = ReadInt("Код статусу (1 - Прийнято, 2 - В роботі, 3 - Готово, 4 - Видано): ", 1, 4);

            ids[count] = nextId;
            clients[count] = client;
            devices[count] = device;
            acceptedDates[count] = date;
            costs[count] = cost;
            statusIds[count] = status;

            count++;
            nextId++;

            Console.WriteLine($"\nДодано заявку №{ids[count - 1]}.");
        }

        static void ShowAllRequests()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4} | {"Клієнт",-22} | {"Пристрій",-22} | {"Дата прийому",-12} | {"Вартість, грн",13} | {"Статус",6}");
            Console.WriteLine(new string('-', 93));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{ids[i],4} | {clients[i],-22} | {devices[i],-22} | {acceptedDates[i]:dd.MM.yyyy}   | {costs[i],13:F2} | {statusIds[i],6}");
            }

            Console.WriteLine(new string('-', 93));
            Console.WriteLine($"Всього записів: {count}.");

            double totalCost = CalculateTotalCost(costs, count);
            Console.WriteLine($"Загальна вартість усіх ремонтів: {totalCost:F2} грн.");
        }

        static void SeedData()
        {
            string[] sampleClients = {
                "Коваленко О.П.",
                "Шевченко М.І.",
                "Бондаренко В.С.",
                "Ткаченко І.В.",
                "Мельник А.Д.",
                "Кравченко Н.О."
            };

            string[] sampleDevices = {
                "Ноутбук Lenovo IdeaPad",
                "Смартфон Samsung S23",
                "Планшет Apple iPad Air",
                "Монітор Dell UltraSharp",
                "Ноутбук ASUS ROG Strix",
                "Смартфон iPhone 14 Pro"
            };

            DateTime[] sampleDates = {
                new DateTime(2026, 11, 20),
                new DateTime(2026, 11, 22),
                new DateTime(2026, 11, 25),
                new DateTime(2026, 12, 01),
                new DateTime(2026, 12, 05),
                new DateTime(2026, 12, 10)
            };

            double[] sampleCosts = { 1850.00, 3200.50, 1400.00, 950.00, 4500.00, 2800.00 };
            int[] sampleStatuses = { 4, 3, 2, 4, 2, 1 };

            int addedCount = 0;

            for (int i = 0; i < sampleClients.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене, додано лише частину тестових даних.");
                    break;
                }

                ids[count] = nextId;
                clients[count] = sampleClients[i];
                devices[count] = sampleDevices[i];
                acceptedDates[count] = sampleDates[i];
                costs[count] = sampleCosts[i];
                statusIds[count] = sampleStatuses[i];

                count++;
                nextId++;
                addedCount++;
            }

            Console.WriteLine($"Успішно додано тестових записів: {addedCount}.");
        }

        static double CalculateTotalCost(double[] costsArray, int currentCount)
        {
            if (currentCount == 0)
            {
                return 0.0;
            }

            double sum = 0;
            for (int i = 0; i < currentCount; i++)
            {
                sum += costsArray[i];
            }

            return sum;
        }


        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Помилка: поле не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Помилка: потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input != null)
                {
                    input = input.Replace(',', '.');
                }

                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Помилка: потрібне число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Помилка: введіть коректну дату у форматі дд.мм.рррр (наприклад, 12.12.2026).");
            }
        }
    }
}