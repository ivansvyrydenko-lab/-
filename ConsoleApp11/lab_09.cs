using System;
using System.Text;

namespace TechRepairServiceLab9
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            double[] repairCosts = new double[Capacity];
            int count = 0;

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== СЕРВІС РЕМОНТУ ТЕХНІКИ ===");
                Console.WriteLine("1. Додати вартість ремонту");
                Console.WriteLine("2. Вивести таблицю вартостей ремонтів");
                Console.WriteLine("3. Показати статистику та найдорожчий ремонт");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть вартість ремонту (грн): ");
                        if (double.TryParse(Console.ReadLine(), out double newCost) && newCost > 0)
                        {
                            int countBefore = count;
                            AddRepairCost(repairCosts, ref count, newCost, Capacity);

                            if (count > countBefore)
                            {
                                Console.WriteLine($"Успішно додано! Кількість записів: {countBefore} -> {count}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Помилка: введіть коректне додатне число.");
                        }
                        break;

                    case "2":
                        PrintRepairCosts(repairCosts, count);
                        break;

                    case "3":
                        CalculateStatistics(repairCosts, count, out double totalSum, out double averageCost);
                        bool hasMax = FindMaxRepairCost(repairCosts, count, out double maxCost, out int maxIndex);

                        Console.WriteLine("--- Статистика сервісу ремонту ---");
                        if (hasMax)
                        {
                            Console.WriteLine($"Кількість виконаних ремонтів: {count}");
                            Console.WriteLine($"Загальна виручка: {totalSum:F2} грн");
                            Console.WriteLine($"Середній чек ремонту: {averageCost:F2} грн");
                            Console.WriteLine($"Найдорожчий ремонт: №{maxIndex + 1} на суму {maxCost:F2} грн");
                        }
                        else
                        {
                            Console.WriteLine("Список ремонтів порожній. Немає даних для статистики.");
                        }
                        break;

                    case "0":
                        isRunning = false;
                        Console.WriteLine("Роботу завершено.");
                        break;

                    default:
                        Console.WriteLine("Невідома команда. Спробуйте ще раз.");
                        break;
                }
            }
        }

        static void AddRepairCost(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: база ремонтів заповнена (досягнуто ліміту 100 записів).");
                return;
            }

            values[count] = newValue;
            count++;
        }

        static void PrintRepairCosts(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Журнал ремонтів порожній.");
                return;
            }

            Console.WriteLine("+-------+-----------------------+");
            Console.WriteLine("| № з/п | Вартість ремонту, грн |");
            Console.WriteLine("+-------+-----------------------+");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"| {i + 1,-5} | {values[i],21:F2} |");
            }
            Console.WriteLine("+-------+-----------------------+");
        }

        static bool FindMaxRepairCost(double[] values, int count, out double maxValue, out int maxIndex)
        {
            if (count <= 0)
            {
                maxValue = 0;
                maxIndex = -1;
                return false;
            }

            maxValue = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }

            return true;
        }

        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }
    }
}