using System;
using System.Linq;
using System.Text;

namespace ArrayThresholdCheck
{
    class Program
    {
        static void Main(string[] args)
        {
            // Укр мова для консолі
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Створеня масиву з випадковими числами від 1 до 20
            int[] numbers = new int[10]; // створюємо масив на 10 елементів
            Random rand = new Random();

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rand.Next(1, 21); // випадкові числа від 1 до 20
            }

            Console.WriteLine("--- Пошук елементів, менших за задане число ---");
            Console.WriteLine("\nПочатковий масив:");
            Console.WriteLine(string.Join(", ", numbers));
            Console.WriteLine("---------------------------------------------");

            //  Введення параметра користувачем
            Console.Write("Введіть число-поріг (наприклад, 7): ");
            if (!int.TryParse(Console.ReadLine(), out int threshold))
            {
                Console.WriteLine("Помилка: введено не коректне число.");
                return;
            }

            // Підрахунок кількості елементів, які менші за поріг
            int countLessThanThreshold = 0;

            // Варіант 1: звичайний цикл для підрахунку
            foreach (int num in numbers)
            {
                if (num < threshold)
                {
                    countLessThanThreshold++;
                }
            }

            // Варіант 2 (альтернативний через LINQ в один рядок):
            

            // 4. Виведення результату
            Console.WriteLine($"\nКількість елементів, які менші за {threshold}: {countLessThanThreshold}");

            // Елементи, які менші за поріг
            Console.Write("Ці елементи: ");
            var filteredElements = numbers.Where(num => num < threshold);
            if (filteredElements.Any())
            {
                Console.WriteLine(string.Join(", ", filteredElements));
            }
            else
            {
                Console.WriteLine("відсутні (немає чисел, менших за вказане)");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}