// See https://aka.ms/new-console-template for more information


//1)
//using System;
//using System.IO;
//class Program
//{
//    static bool IsPrime(int n)
//    {
//        if (n < 2) return false;
//        for (int i = 2; i <= Math.Sqrt(n); i++)
//            if (n % i == 0) return false;
//        return true;
//    }
//    static bool IsFibonacci(int n)
//    {
//        int a = 0, b = 1;
//        while (a <= n)
//        {
//            if (a == n) return true;
//            int temp = a + b;
//            a = b;
//            b = temp;
//        }
//        return false;
//    }
//    static void Main()
//    {
//        Random rnd = new Random();
//        StreamWriter primeFile = new StreamWriter("prime.txt");
//        StreamWriter fibFile = new StreamWriter("fibonacci.txt");
//        int primeCount = 0;
//        int fibCount = 0;
//        for (int i = 0; i < 100; i++)
//        {
//            int num = rnd.Next(1, 500);

//            if (IsPrime(num))
//            {
//                primeFile.WriteLine(num);
//                primeCount++;
//            }

//            if (IsFibonacci(num))
//            {
//                fibFile.WriteLine(num);
//                fibCount++;
//            }
//        }
//        primeFile.Close();
//        fibFile.Close();
//        Console.WriteLine($"Простих чисел: {primeCount}");
//        Console.WriteLine($"Чисел Фібоначчі: {fibCount}");
//    }
//}


//2)
//using System;
//using System.IO;
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть шлях до файлу: ");
//        string path = Console.ReadLine();
//        Console.Write("Слово для пошуку: ");
//        string find = Console.ReadLine();
//        Console.Write("Слово для заміни: ");
//        string replace = Console.ReadLine();
//        string text = File.ReadAllText(path);
//        int count = 0;
//        int index = 0;
//        while ((index = text.IndexOf(find, index)) != -1)
//        {
//            count++;
//            index += find.Length;
//        }
//        text = text.Replace(find, replace);
//        File.WriteAllText(path, text);
//        Console.WriteLine($"Заміна виконана. Кількість замін: {count}");
//    }
//}


//4)

using System;
using System.IO;
class Program
{
    static void Main()
    {
        Console.Write("Введіть шлях до файлу: ");
        string path = Console.ReadLine();
        string text = File.ReadAllText(path);
        char[] chars = text.ToCharArray();
        Array.Reverse(chars);
        string newPath = "reversed.txt";
        File.WriteAllText(newPath, new string(chars));
        Console.WriteLine("Файл створено: reversed.txt");
    }
}



