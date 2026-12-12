using System;
using System.Text;

namespace TechRepairService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        HandleSingleRepairCalculation();
                        Pause();
                        break;
                    case "3":
                        HandleCostTabulation();
                        Pause();
                        break;
                    case "4":
                        HandleWorkloadTable();
                        Pause();
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Помилка: немає такого пункту меню.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=== СЕРВІС РЕМОНТУ ТЕХНІКИ ===");
            Console.WriteLine("1 — Про програму та сутність");
            Console.WriteLine("2 — Розрахунок вартості одного ремонту");
            Console.WriteLine("3 — Таблиця вартості ремонту (табулювання)");
            Console.WriteLine("4 — Завантаженість майстрів за тиждень");
            Console.WriteLine("0 — Вихід");
            Console.Write("\nВаш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey(true);
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== ІНФОРМАЦІЯ ПРО ПРОЄКТ ===");
            Console.WriteLine("Тема: Сервіс ремонту техніки");
            Console.WriteLine("Сутність: Замовлення на ремонт (RepairOrder)");
            Console.WriteLine("\nПоля сутності та їх типи:");
            Console.WriteLine(" - Id (int) — унікальний номер замовлення");
            Console.WriteLine(" - DeviceName (string) — назва та модель техніки");
            Console.WriteLine(" - WorkHours (double) — витрачений час майстра (год)");
            Console.WriteLine(" - HourlyRate (double) — ставка майстра за годину (грн)");
            Console.WriteLine(" - PartsCost (double) — вартість запчастин (грн)");
            Console.WriteLine(" - IsCompleted (bool) — статус готовності ремонту");
        }

        static double CalculateRepairCost(double hours, double rate, double partsCost)
        {
            return hours * rate + partsCost;
        }

        static double CalculateWorkloadPercent(int completedOrders, int maxCapacity)
        {
            if (maxCapacity <= 0)
            {
                return 0;
            }
            return (double)completedOrders / maxCapacity * 100.0;
        }

        static void HandleSingleRepairCalculation()
        {
            Console.WriteLine("=== РОЗРАХУНОК ВАРТОСТІ РЕМОНТУ ===");
            double hours = ReadDouble("Введіть кількість годин роботи (0.5 - 100): ", 0.5, 100);
            double rate = ReadDouble("Введіть ставку майстра за годину, грн (100 - 5000): ", 100, 5000);
            double parts = ReadDouble("Введіть вартість запчастин, грн (0 - 100000): ", 0, 100000);

            double totalCost = CalculateRepairCost(hours, rate, parts);
            Console.WriteLine($"\nЗагальна вартість ремонту становить: {totalCost:F2} грн.");
        }

        static void HandleCostTabulation()
        {
            Console.WriteLine("=== ТАБУЛЮВАННЯ ВАРТОСТІ РЕМОНТУ ВІД ЧАСУ РОБОТИ ===");
            double rate = ReadDouble("Введіть погодинну ставку майстра, грн (100 - 5000): ", 100, 5000);
            double parts = ReadDouble("Введіть фіксовану вартість запчастин, грн (0 - 50000): ", 0, 50000);

            double startHours = ReadDouble("Початкова кількість годин (0.5 - 50): ", 0.5, 50);
            double endHours = ReadDouble($"Кінцева кількість годин ({startHours} - 100): ", startHours, 100);
            double step = ReadDouble("Крок зміни годин (0.5 - 20): ", 0.5, 20);

            Console.WriteLine();
            PrintCostTable(startHours, endHours, step, rate, parts);
        }

        static void PrintCostTable(double startHours, double endHours, double step, double rate, double partsCost)
        {
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("| Час роботи (год) | Вартість (грн)     |");
            Console.WriteLine("-----------------------------------------");

            for (double h = startHours; h <= endHours + 0.0001; h += step)
            {
                double cost = CalculateRepairCost(h, rate, partsCost);
                Console.WriteLine($"| {h,16:F1} | {cost,18:F2} |");
            }

            Console.WriteLine("-----------------------------------------");
        }

        static void HandleWorkloadTable()
        {
            Console.WriteLine("=== ЗАВАНТАЖЕНІСТЬ СЕРВІСУ ЗА ДНЯМИ ТИЖНЯ ===");
            int maxDailyOrders = ReadInt("Введіть максимальну норму замовлень на день (1 - 50): ", 1, 50);
            int daysCount = ReadInt("За скільки днів вивести статистику (1 - 7): ", 1, 7);

            string[] days = { "Понеділок", "Вівторок", "Середа", "Четвер", "П'ятниця", "Субота", "Неділя" };
            int[] orders = { 12, 15, 9, 18, 20, 7, 3 };

            Console.WriteLine();
            PrintWorkloadTable(days, orders, daysCount, maxDailyOrders);
        }

        static void PrintWorkloadTable(string[] days, int[] orders, int count, int maxCapacity)
        {
            Console.WriteLine("---------------------------------------------------------");
            Console.WriteLine("| День тижня   | Замовлень | Завантаженість (%)         |");
            Console.WriteLine("---------------------------------------------------------");

            double totalPercent = 0;

            for (int i = 0; i < count; i++)
            {
                double percent = CalculateWorkloadPercent(orders[i], maxCapacity);
                totalPercent += percent;
                Console.WriteLine($"| {days[i],-12} | {orders[i],9} | {percent,25:F1}% |");
            }

            Console.WriteLine("---------------------------------------------------------");
            double avgPercent = count > 0 ? totalPercent / count : 0;
            Console.WriteLine($"Середня завантаженість за період: {avgPercent:F1}%");
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }
    }
}