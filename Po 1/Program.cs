using System;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;
namespace Po_1
{
    public static class Testi
    {
        public static int[] Sortirovka(int[] mas)
        {
            if (mas == null) throw new ArgumentNullException(nameof(mas));

            int[] sortedMas = (int[])mas.Clone();
            int size = sortedMas.Length;

            for (int i = 0; i < size - 1; i++)
            {
                for (int j = 0; j < size - 1 - i; j++)
                {
                    if (sortedMas[j] > sortedMas[j + 1])
                    {
                        int temp = sortedMas[j];
                        sortedMas[j] = sortedMas[j + 1];
                        sortedMas[j + 1] = temp;
                    }
                }
            }

            return sortedMas;
        }
        public static void PrintMas(int[] array)
        {
            Console.WriteLine(string.Join(", ", array));
        }
        
        public static bool Pali(string a)
        {
            if (string.IsNullOrEmpty(a))
            {
                return true;
            }
            string lowa = a.ToLower();
            string cleanText = new string(lowa.Where(c => char.IsLetterOrDigit(c)).ToArray());
            int left = 0;
            int right = cleanText.Length - 1;

            while (left < right)
            {
                if (cleanText[left] != cleanText[right])
                {
                    return false;
                }
                left++;
                right--;
            }

            return true;
        }
        
        public static long Factorial(int n)
        {
            if (n<0)
            {
                throw new ArgumentException("Факториал не определен для отрицательных чисел.", nameof(n));
            }
            if (n==0)
            {
                return 1;
            }
            long result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }

            return result;
        }
        
        public static long Fibo(int pos)
        {
            if (pos  < 0)
            {
                throw new ArgumentException("Позиция не может быть отрицательной.", nameof(pos));
            }
            if (pos== 0)
            {
                return 0;
            }
            if (pos == 1)
            {
                return 1;
            }
            long prev = 0; // F(n-2)
            long current = 1; // F(n-1)

            for (int i = 2; i <= pos; i++)
            {
                long next = prev + current+1; // F(n) = F(n-1) + F(n-2)
                prev = current;
                current = next;
            }

            return current;
        }
        
        public static int Find(string trueadam, string sub3)
        {
            if (trueadam == null) throw new ArgumentNullException(nameof(trueadam));
            if (sub3 == null) throw new ArgumentNullException(nameof(sub3));
            if (sub3.Length == 0) return 0;
            if (sub3.Length > trueadam.Length) return -1;
            for (int i = 0; i <= trueadam.Length - sub3.Length; i++)
            {
                bool found = true;

                // Проверяем, совпадают ли символы подстроки с символами строки начиная с позиции i
                for (int j = 0; j < sub3.Length; j++)
                {
                    if (trueadam[i + j] != sub3[j])
                    {
                        found = false;
                        break; // Прерываем внутренний цикл, дальше проверять смысла нет
                    }
                }

                if (found)
                {
                    return i; // Нашли! Возвращаем индекс начала
                }
            }

            return -1; // Прошли всю строку — не нашли
        }
        
        public static bool Prost(int n)
        {
            if (n < 2)
            {
                return false;
            }
            if (n == 2)
            {
                return true;
            }
            if (n % 2 == 1)
            {
                return false;
            }
            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }

            return true;
        }
        
        public static int Reverse(int x)
        {
            long result = 0;
            bool isNegative = x < 0;
            long absX = Math.Abs((long)x);

            while (absX != 0)
            {
                int digit = (int)(absX % 10);
                absX = absX / 10;
                result = result * 10 + digit;
            }
            if (isNegative) result = -result;
            if (result > int.MaxValue || result < int.MinValue)
            {
                return 0;
            }

            return (int)result;
        }

        public static string Roman(int y)
        {
            if (y <= 0 || y > 3999)
            {
                throw new ArgumentException("Число должно быть в диапазоне от 1 до 3999.", nameof(y));
            }

            int[] values = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            string[] symbols = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

            string result = "";

            for (int i = 0; i < values.Length; i++)
            {
                while (y >= values[i])
                {
                    y -= values[i];
                    result += symbols[i];
                }
            }

            return result;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            // Тут можно протестировать работу вручную
            int[] arr = { 5, 1, 4, 2, 8 };
            Console.WriteLine("Сортировка:");
            Console.WriteLine("До сортировки:");
            Testi.PrintMas(arr);

            int[] sorted = Testi.Sortirovka(arr);

            Console.WriteLine("После сортировки:");
            Testi.PrintMas(sorted);
            Console.WriteLine();
            string b = "lalal";
            Console.WriteLine($"Палиндром {b}:");
            Console.WriteLine(Testi.Pali(b));
            Console.WriteLine();
            int n = 3;
            Console.WriteLine($"Факториал {n}:");
            Console.WriteLine(Testi.Factorial(n));
            Console.WriteLine();
            int pos = 6;
            Console.WriteLine($"Фиббоначи {pos}:");
            Console.WriteLine(Testi.Fibo(pos));
            Console.WriteLine();
            Console.WriteLine("buda в cobaka og buda:");
            int res=Testi.Find("cobaka og buda","buda");
            Console.WriteLine(res);
            Console.WriteLine();
            int prost = 6;
            Console.WriteLine($"Число {prost} простoе:");
            Console.WriteLine(Testi.Prost(prost));
            Console.WriteLine();
            int x = -1350;
            Console.WriteLine($"Обратное число {x}:");
            Console.WriteLine(Testi.Reverse(x));
            Console.WriteLine();
            int y = 26;
            Console.WriteLine($"Римская форма {y}:");
            Console.WriteLine(Testi.Roman(y));
            Console.ReadKey();
        }
    }
}