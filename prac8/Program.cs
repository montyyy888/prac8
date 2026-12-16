using System;
using System.Globalization;
using System.Text;

namespace Practice07
{
    internal class Program
    {
        static int comparisons;
        static int swaps;
        static int shifts;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("Завдання 1. Пошук артикула");
            string[] articles = { "KB-4471", "MS-0912", "HD-2203", "KB-0058", "CB-1180", "MS-3307", "SSD-512" };
            FindArticle(articles, "KB-4471");
            FindArticle(articles, "SSD-512");
            FindArticle(articles, "XX-0000");

            Console.WriteLine();
            Console.WriteLine("Завдання 2. Бульбашка з прапорцем");
            double[] a = { 349.90, 87.50, 1249.00, 15.75, 612.30, 199.99 };
            double[] b = { 15.75, 87.50, 199.99, 349.90, 612.30, 1249.00 };
            double[] c = { 1249.00, 612.30, 349.90, 199.99, 87.50, 15.75 };
            Console.WriteLine("Набір a:");
            BubbleSortPrices(a);
            Console.WriteLine("Набір b:");
            BubbleSortPrices(b);
            Console.WriteLine("Набір c:");
            BubbleSortPrices(c);

            Console.WriteLine();
            Console.WriteLine("Завдання 3. Вставки");
            int[] weights = { 1840, 320, 2575, 960, 4100, 455, 1230 };
            InsertionSortWeights(weights);

            Console.WriteLine();
            Console.WriteLine("Завдання 4. Сортування за спаданням");
            int[] scores = { 72, 91, 64, 88, 55, 91, 78 };
            SortDescending(scores);

            Console.WriteLine();
            Console.WriteLine("Завдання 5. Реєстр пасажирів");
            int[] tickets = { 4192, 1087, 3350, 2016, 1204, 4871, 2290 };
            string[] names = { "Коваль", "Марчук", "Бойко", "Гуменюк", "Шевчук", "Ткач", "Лозан" };
            Console.WriteLine("До сортування:");
            PrintRegistry(tickets, names);
            SortRegistry(tickets, names);
            Console.WriteLine("Після сортування:");
            PrintRegistry(tickets, names);
            FindPassenger(tickets, names, 1087);
            FindPassenger(tickets, names, 3350);
            FindPassenger(tickets, names, 4871);
            FindPassenger(tickets, names, 9999);

            Console.WriteLine("Реєстр з одного пасажира:");
            int[] oneT = { 5001 };
            string[] oneN = { "Мельник" };
            SortRegistry(oneT, oneN);
            PrintRegistry(oneT, oneN);
            FindPassenger(oneT, oneN, 5001);

            Console.WriteLine("Реєстр з однаковими номерами:");
            int[] dupT = { 3000, 1500, 3000, 1500 };
            string[] dupN = { "Іваненко", "Петренко", "Сидоренко", "Левченко" };
            PrintRegistry(dupT, dupN);
            SortRegistry(dupT, dupN);
            Console.WriteLine("Після сортування:");
            PrintRegistry(dupT, dupN);
            FindPassenger(dupT, dupN, 3000);

            Console.WriteLine();
            Console.WriteLine("Самостійне 1. Порівняння без прапорця");
            foreach (int n in new[] { 6, 10, 100 })
            {
                int formula = n * (n - 1) / 2;
                if (n <= 10)
                {
                    int[] test = new int[n];
                    for (int i = 0; i < n; i++) test[i] = n - i;
                    int counted = BubbleNoFlag(test);
                    Console.WriteLine($"n = {n}: за формулою {formula}, лічильник {counted}");
                }
                else
                {
                    Console.WriteLine($"n = {n}: за формулою {formula}");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Самостійне 2. Усі входження");
            int[] orders = { 14, 3, 27, 9, 21, 3, 18, 6 };
            FindAll(orders, 3);
            FindAll(orders, 100);

            Console.WriteLine();
            Console.WriteLine("Самостійне 3. Медіана і середнє");
            int[] salaries = { 14200, 15800, 13900, 16500, 87000 };
            double median = Median(salaries);
            double mean = Mean(salaries);
            Console.WriteLine($"Масив після виклику: {string.Join(" ", salaries)}");
            Console.WriteLine($"Медіана: {median}, середнє: {mean}");
        }

        static int FindArticle(string[] articles, string key)
        {
            comparisons = 0;
            int result = -1;
            for (int i = 0; i < articles.Length; i++)
            {
                comparisons++;
                if (articles[i] == key)
                {
                    result = i;
                    break;
                }
            }
            Console.WriteLine($"Артикул {key}: індекс {result}, порівнянь {comparisons}");
            return result;
        }

        static void BubbleSortPrices(double[] prices)
        {
            comparisons = 0;
            swaps = 0;
            int passes = 0;
            Console.WriteLine("  Початок: " + Format(prices));
            for (int pass = 1; pass < prices.Length; pass++)
            {
                passes++;
                bool swapped = false;
                for (int j = 0; j < prices.Length - pass; j++)
                {
                    comparisons++;
                    if (prices[j] > prices[j + 1])
                    {
                        double temp = prices[j];
                        prices[j] = prices[j + 1];
                        prices[j + 1] = temp;
                        swaps++;
                        swapped = true;
                    }
                }
                Console.WriteLine($"  Прохід {pass}: " + Format(prices));
                if (!swapped) break;
            }
            Console.WriteLine($"  Проходів: {passes}, порівнянь: {comparisons}, обмінів: {swaps}");
        }

        static void InsertionSortWeights(int[] weights)
        {
            comparisons = 0;
            shifts = 0;
            Console.WriteLine("  Початок: " + string.Join(" ", weights));
            for (int i = 1; i < weights.Length; i++)
            {
                int key = weights[i];
                int j = i - 1;
                while (j >= 0)
                {
                    comparisons++;
                    if (weights[j] <= key) break;
                    weights[j + 1] = weights[j];
                    shifts++;
                    j--;
                }
                weights[j + 1] = key;
                Console.WriteLine($"  Крок {i}: " + string.Join(" ", weights));
            }
            Console.WriteLine($"  Порівнянь: {comparisons}, зсувів: {shifts}");
        }

        static void SortDescending(int[] scores)
        {
            comparisons = 0;
            swaps = 0;
            for (int pass = 1; pass < scores.Length; pass++)
            {
                bool swapped = false;
                for (int j = 0; j < scores.Length - pass; j++)
                {
                    comparisons++;
                    if (scores[j] < scores[j + 1])
                    {
                        int temp = scores[j];
                        scores[j] = scores[j + 1];
                        scores[j + 1] = temp;
                        swaps++;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
            Console.WriteLine("  Результат: " + string.Join(" ", scores));
            Console.WriteLine($"  Порівнянь: {comparisons}, обмінів: {swaps}");
            int max = scores[0], min = scores[0];
            foreach (int s in scores)
            {
                if (s > max) max = s;
                if (s < min) min = s;
            }
            Console.WriteLine($"  Перший = максимум ({max}): {scores[0] == max}, останній = мінімум ({min}): {scores[scores.Length - 1] == min}");
        }

        static void PrintRegistry(int[] tickets, string[] names)
        {
            Console.WriteLine("  Квиток  Прізвище");
            for (int i = 0; i < tickets.Length; i++)
                Console.WriteLine($"  {tickets[i],-7} {names[i]}");
        }

        static void SortRegistry(int[] tickets, string[] names)
        {
            comparisons = 0;
            shifts = 0;
            for (int i = 1; i < tickets.Length; i++)
            {
                int keyTicket = tickets[i];
                string keyName = names[i];
                int j = i - 1;
                while (j >= 0)
                {
                    comparisons++;
                    if (tickets[j] <= keyTicket) break;
                    tickets[j + 1] = tickets[j];
                    names[j + 1] = names[j];
                    shifts++;
                    j--;
                }
                tickets[j + 1] = keyTicket;
                names[j + 1] = keyName;
            }
            Console.WriteLine($"  Порівнянь: {comparisons}, зсувів: {shifts}");
        }

        static int FindPassenger(int[] tickets, string[] names, int ticket)
        {
            comparisons = 0;
            int result = -1;
            for (int i = 0; i < tickets.Length; i++)
            {
                comparisons++;
                if (tickets[i] == ticket)
                {
                    result = i;
                    break;
                }
            }
            string text = result == -1 ? "квиток не зареєстровано" : names[result];
            Console.WriteLine($"  Квиток {ticket}: {text} (порівнянь {comparisons})");
            return result;
        }

        static int BubbleNoFlag(int[] a)
        {
            comparisons = 0;
            for (int pass = 1; pass < a.Length; pass++)
            {
                for (int j = 0; j < a.Length - pass; j++)
                {
                    comparisons++;
                    if (a[j] > a[j + 1])
                    {
                        int temp = a[j];
                        a[j] = a[j + 1];
                        a[j + 1] = temp;
                    }
                }
            }
            return comparisons;
        }

        static void FindAll(int[] a, int key)
        {
            comparisons = 0;
            int count = 0;
            string indexes = "";
            for (int i = 0; i < a.Length; i++)
            {
                comparisons++;
                if (a[i] == key)
                {
                    count++;
                    indexes += (indexes == "" ? "" : ", ") + i;
                }
            }
            if (count == 0)
                Console.WriteLine($"  Ключ {key} не трапляється (порівнянь {comparisons})");
            else
                Console.WriteLine($"  Ключ {key}: індекси {indexes}, кількість {count} (порівнянь {comparisons})");
        }

        static double Median(int[] a)
        {
            int[] copy = (int[])a.Clone();
            comparisons = 0;
            for (int i = 1; i < copy.Length; i++)
            {
                int key = copy[i];
                int j = i - 1;
                while (j >= 0)
                {
                    comparisons++;
                    if (copy[j] <= key) break;
                    copy[j + 1] = copy[j];
                    j--;
                }
                copy[j + 1] = key;
            }
            int n = copy.Length;
            if (n % 2 == 1) return copy[n / 2];
            return (copy[n / 2 - 1] + copy[n / 2]) / 2.0;
        }

        static double Mean(int[] a)
        {
            double sum = 0;
            foreach (int x in a) sum += x;
            return sum / a.Length;
        }

        static string Format(double[] a)
        {
            string[] parts = new string[a.Length];
            for (int i = 0; i < a.Length; i++) parts[i] = a[i].ToString("F2");
            return string.Join(" ", parts);
        }
    }
}