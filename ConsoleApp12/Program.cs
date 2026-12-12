using System;
using System.Globalization;
using System.Text;

namespace TechRepairService
{
    internal class Program
    {
        // Оголошення константи місткості та паралельних масивів сутності
        const int Capacity = 100;

        static int[] ids = new int[Capacity];
        static string[] clients = new string[Capacity];
        static string[] devices = new string[Capacity];
        static DateTime[] acceptedDates = new DateTime[Capacity];
        static double[] costs = new double[Capacity];
        static int[] statusIds = new int[Capacity];

        static int count = 0;   // Поточна кількість записів
        static int nextId = 1;  // Лічильник номерів заявок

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
                        Console.WriteLine("Функція перегляду в розробці...");
                        break;
                    case 2:
                        Console.WriteLine("Функція додавання в розробці...");
                        break;
                    case 3:
                        Console.WriteLine("Функція автозаповнення в розробці...");
                        break;
                    case 0:
                        isRunning = false;
                        Console.WriteLine("Роботу завершено.");
                        break;
                }
            }
        }

        // --- Допоміжні методи зчитування та перевірки даних ---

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