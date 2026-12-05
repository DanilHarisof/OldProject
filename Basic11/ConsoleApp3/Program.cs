using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Введите:\n 1-1 задание\n 2-2 задание\n 3-3 задание\n 4-4 задание\n 5-5задание");
                int komanda = int.Parse(Console.ReadLine());
                switch (komanda)
                {
                    case 1:
                        Console.WriteLine("Введите k:");
                        int k = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите n:");
                        int n = int.Parse(Console.ReadLine());

                        if (n > k && k > 0)
                        {
                            Console.WriteLine("Количество сочетаний = " + Sochetania(n) / (Sochetania(k) * Sochetania(n - k)));
                        }
                        else
                        {
                            Console.WriteLine("Нельзя посчитать, n должнобыть > k, а k > 0");
                        }
                        break;
                    case 2:
                        Console.Write("Введите число a: ");
                        int a = int.Parse(Console.ReadLine());
                        Console.Write("Введите число b: ");
                        int b = int.Parse(Console.ReadLine());
                        Console.WriteLine($"До Swap: a = {a}, b = {b}");
                        Swap(ref a, ref b);
                        Console.WriteLine($"После Swap: a = {a}, b = {b}");
                        break;
                    case 3:
                        Console.Write("Введите число a: ");
                        int A = int.Parse(Console.ReadLine());
                        Console.Write("Введите число b: ");
                        int B = int.Parse(Console.ReadLine());
                        NumberA_B(A, B);
                        break;
                    case 4:
                        Console.WriteLine("Введите число n:");
                        int N = int.Parse(Console.ReadLine());
                        Console.WriteLine(SummN(N));
                        break;
                    case 5:
                        Console.WriteLine("Введите m");
                        int m = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите n");
                        int n1 = int.Parse(Console.ReadLine());
                        Console.WriteLine(Akkerman(m, n1));
                        break;
                }
            }
            Console.ReadKey();
        }



        // 1
        public static int Sochetania(int a)
        {
            if (a != 0)
                if (a - 1 != 0)
                    return a * Sochetania(a - 1);
                else
                    return a;
            else
                return 1;
        }


        // 2
        public static void Swap(ref int a, ref int b)
        {
            int c = a;
            a = b;
            b = c;
        }

        //3
        public static void NumberA_B(int A, int B)
        {
            if (A < B)
            {
                Console.WriteLine(A);
                NumberA_B(A + 1, B);
            }
            else if (B < A)
            {
                Console.WriteLine(B);
                NumberA_B(A, B + 1);
            }
            else
            {
                Console.WriteLine(A);
            }
        }

        //4
        public static int SummN(int N)
        {
            if (N > 0)
            {
                if (N == 1)
                {
                    return 5;
                }
                return 5 * N + SummN(N - 1);
            }
            else
            {
                return 0;
            }
        }

        // 5
        public static int Akkerman(int m, int n1)
        {
            if (m > 0 && n1 == 0)
            {
                Akkerman(m - 1, 1);
            }
            else if (m > 0 && n1 > 0)
            {
                Akkerman(m - 1, Akkerman(m, n1 - 1));
            }
            else
            {
                return n1 + 1;
            }
            return 0;
        }
    }
}
