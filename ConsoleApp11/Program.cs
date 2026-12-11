using System;
using System.Text;

namespace TechRepairServiceLab9
{
    class Program
    {
        static void Main(string[] args)
        {
            // Налаштування кодування для коректного відображення української мови
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Рівень А (п. 1): Оголошення масиву на 100 елементів та лічильника у Main
            const int Capacity = 100;
            double[] repairCosts = new double[Capacity];
            int count = 0;

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== СЕРВІС РЕМОНТУ ТЕХНІКИ  ===");
                Console.WriteLine("1. Додати вартість ремонту (Рівень А.1 / Рівень Б)");
                Console.WriteLine("2. Вивести таблицю вартостей ремонтів (Рівень А.2)");
                Console.WriteLine("3. Показати статистику та найдорожчий ремонт (Рівень А.3 / Рівень Б)");
                Console.WriteLine("4. Видалити запис про ремонт за номером (Рівень Б)");
                Console.WriteLine("5. Провести дослід: значимий тип проти посилального (Рівень А.4)");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        // Збір введення відбувається виключно в Main
                        Console.Write("Введіть вартість ремонту (грн): ");
                        if (double.TryParse(Console.ReadLine(), out double newCost) && newCost > 0)
                        {
                            int countBefore = count;
                            AddRepairCost(repairCosts, ref count, newCost, Capacity);

                            // Перевірка, що лічильник у Main змінився (Рівень А.1)
                            if (count > countBefore)
                            {
                                Console.WriteLine($"Успішно додано! Кількість записів у Main змінилася: {countBefore} -> {count}.");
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
                        // Отримуємо суму і середнє через out
                        CalculateStatistics(repairCosts, count, out double totalSum, out double averageCost);
                        // Отримуємо максимальну вартість та її індекс через out (Рівень А.3)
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

                    case "4":
                        if (count == 0)
                        {
                            Console.WriteLine("Список порожній, немає чого видаляти.");
                            break;
                        }

                        PrintRepairCosts(repairCosts, count);
                        Console.Write($"Введіть номер ремонту для видалення (від 1 до {count}): ");
                        if (int.TryParse(Console.ReadLine(), out int recordNumber))
                        {
                            // Користувач бачить нумерацію з 1, тому передаємо індекс (recordNumber - 1)
                            RemoveAt(repairCosts, ref count, recordNumber - 1);
                        }
                        else
                        {
                            Console.WriteLine("Помилка: введіть ціле число.");
                        }
                        break;

                    case "5":
                        // Демонстрація різниці між передаванням за значенням та за посиланням (Рівень А.4)
                        RunExperiment();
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

        /// <summary>
        /// Рівень А (п. 1) та Рівень Б: Додає вартість ремонту в масив і збільшує лічильник за посиланням (ref).
        /// </summary>
        static void AddRepairCost(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: база ремонтів заповнена (досягнуто ліміту 100 записів).");
                return;
            }

            values[count] = newValue;
            count++; // Зміна відобразиться у змінній count в методі Main
        }

        /// <summary>
        /// Рівень А (п. 2): Виводить вміст масиву таблицею з номерами. Не читає клавіатуру.
        /// </summary>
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

        /// <summary>
        /// Рівень А (п. 3): Знаходить найбільшу вартість ремонту та її індекс через out-параметри.
        /// Повертає false, якщо масив порожній.
        /// </summary>
        static bool FindMaxRepairCost(double[] values, int count, out double maxValue, out int maxIndex)
        {
            if (count <= 0)
            {
                // Метод зобов'язаний присвоїти значення out-параметрам перед виходом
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

        /// <summary>
        /// Рівень Б: Обчислює загальну суму та середню вартість ремонтів через out-параметри.
        /// </summary>
        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        /// <summary>
        /// Рівень Б: Видаляє елемент за індексом зі зсувом решти елементів вліво та зменшує лічильник (ref).
        /// </summary>
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: запису з таким номером не існує. Змін не внесено.");
                return;
            }

            double removedPrice = values[index];

            // Зсуваємо елементи вліво, починаючи з видаленого індексу
            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            // Очищаємо останній дубльований елемент і зменшуємо лічильник
            values[count - 1] = 0;
            count--;

            Console.WriteLine($"Запис №{index + 1} (вартість {removedPrice:F2} грн) успішно видалено.");
        }

        /// <summary>
        /// Рівень А (п. 4): Дослід різниці між передаванням значимого типу (int) та посилального (масив).
        /// </summary>
        static void RunExperiment()
        {
            Console.WriteLine("--- ДОСЛІД: Значимий тип (int) vs Посилальний тип (масив) ---");

            // 1. Значимий тип
            int diagnosticsFee = 300;
            Console.WriteLine($"[Значимий тип] До виклику методу: diagnosticsFee = {diagnosticsFee} грн");
            TryIncreaseFeeByValue(diagnosticsFee);
            Console.WriteLine($"[Значимий тип] Після виклику методу: diagnosticsFee = {diagnosticsFee} грн (не змінилося!)\n");

            // 2. Посилальний тип
            int[] partsPrices = { 500, 1200, 850 };
            Console.WriteLine($"[Посилальний тип] До виклику методу: partsPrices[0] = {partsPrices[0]} грн");
            IncreaseFirstPartPrice(partsPrices);
            Console.WriteLine($"[Посилальний тип] Після виклику методу: partsPrices[0] = {partsPrices[0]} грн (змінилося!)");
        }

        // Намагається змінити int без ref (працює з копією)
        static void TryIncreaseFeeByValue(int fee)
        {
            fee += 200;
        }

        // Змінює перший елемент масиву (працює за копією адреси того самого масиву)
        static void IncreaseFirstPartPrice(int[] prices)
        {
            if (prices.Length > 0)
            {
                prices[0] += 200;
            }
        }
    }
}