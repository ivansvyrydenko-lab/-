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
    }
}