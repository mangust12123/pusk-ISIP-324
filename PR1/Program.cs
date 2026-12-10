using System;

namespace ExpenseTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            // Настраиваем консоль для корректного отображения русского текста
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int n;
            Console.Write("Введите количество операций (от 1 до 10): ");
            n = Convert.ToInt32(Console.ReadLine());

            // Проверка: если ввели не от 1 до 10, просим ввести снова
            while (n < 1 || n > 10)
            {
                Console.Write("Неверно! Введите число от 1 до 10: ");
                n = Convert.ToInt32(Console.ReadLine());
            }

            // Создаем массивы для хранения названий и цен
            string[] names = new string[n];
            double[] prices = new double[n];

            // Цикл для ввода данных пользователем
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Трата {i + 1} (название): ");
                names[i] = Console.ReadLine(); // Считываем название целиком

                Console.Write("Сумма: ");
                prices[i] = Convert.ToDouble(Console.ReadLine()); // Считываем цену
            }

            int choice;
            do
            {
                // Выводим меню
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1. Вывод данных");
                Console.WriteLine("2. Статистика");
                Console.WriteLine("3. Сортировка по цене");
                Console.WriteLine("4. Конвертация валюты");
                Console.WriteLine("5. Поиск по названию");
                Console.WriteLine("0. Выход");
                Console.Write("Ваш выбор: ");

                choice = Convert.ToInt32(Console.ReadLine());

                // 1. Вывод данных
                if (choice == 1)
                {
                    Console.WriteLine("\nСписок трат:");
                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine($"{names[i]} - {prices[i]} руб.");
                    }
                }

                // 2. Статистика
                else if (choice == 2)
                {
                    double sum = 0;
                    double min = prices[0];
                    double max = prices[0];

                    for (int i = 0; i < n; i++)
                    {
                        sum += prices[i]; // Считаем сумму
                        if (prices[i] < min) min = prices[i]; // Ищем минимум
                        if (prices[i] > max) max = prices[i]; // Ищем максимум
                    }

                    Console.WriteLine($"\nСумма: {sum}");
                    Console.WriteLine($"Среднее: {sum / n}");
                    Console.WriteLine($"Мин: {min}");
                    Console.WriteLine($"Макс: {max}");
                }

                // 3. Сортировка пузырьком по цене
                else if (choice == 3)
                {
                    for (int i = 0; i < n - 1; i++)
                    {
                        for (int j = 0; j < n - i - 1; j++)
                        {
                            // Если текущий элемент больше следующего, меняем их местами
                            if (prices[j] > prices[j + 1])
                            {
                                // Меняем цены
                                double tempPrice = prices[j];
                                prices[j] = prices[j + 1];
                                prices[j + 1] = tempPrice;

                                // Меняем названия (чтобы они не перепутались)
                                string tempName = names[j];
                                names[j] = names[j + 1];
                                names[j + 1] = tempName;
                            }
                        }
                    }

                    Console.WriteLine("\nОтсортировано по возрастанию:");
                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine($"{names[i]} - {prices[i]} руб.");
                    }
                }

                // 4. Конвертация валюты
                else if (choice == 4)
                {
                    Console.WriteLine("\nКурсы валют:");
                    Console.WriteLine("1 - Доллар (курс 90)");
                    Console.WriteLine("2 - Евро (курс 100)");
                    Console.WriteLine("3 - Свой курс");
                    Console.Write("Выберите валюту: ");

                    int v = Convert.ToInt32(Console.ReadLine());
                    double rate;

                    if (v == 1) rate = 90;
                    else if (v == 2) rate = 100;
                    else
                    {
                        Console.Write("Введите свой курс: ");
                        rate = Convert.ToDouble(Console.ReadLine());
                    }

                    Console.WriteLine("\nЦены в выбранной валюте:");
                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine($"{names[i]} - {prices[i] / rate}");
                    }
                }

                // 5. Поиск по названию
                else if (choice == 5)
                {
                    Console.Write("\nЧто ищем? ");
                    string search = Console.ReadLine();
                    bool found = false; // Флаг, нашли ли мы что-то

                    for (int i = 0; i < n; i++)
                    {
                        // Сравниваем название с поисковым запросом
                        if (names[i] == search)
                        {
                            Console.WriteLine($"Найдено: {names[i]} - {prices[i]} руб.");
                            found = true;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine("Ничего не найдено.");
                    }
                }

            } while (choice != 0); // Цикл работает, пока не выберем 0

            Console.WriteLine("Программа завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}