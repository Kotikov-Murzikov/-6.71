
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        int a = 0, b = 1;
        bool i = false;
        while (b <= n)
        {
            if (b == n)
            {
                i = true;
                break;
            }
            int c = a + b;
            a = b;
            b = c;
        }
        Console.WriteLine($"{i}");
    }
}