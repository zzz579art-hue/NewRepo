using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            string a = "Бабье лето";
            Console.WriteLine(a);
            Console.ForegroundColor = ConsoleColor.Blue;
            string b = "Виктор Никифоров Сиринкс";
            Console.WriteLine(b);
            Console.ForegroundColor = ConsoleColor.Red;
            string c = "Осень терпкая, как ягода-рябина,\nбрызжет соком золотистых дней.\nВот она, хмельная сердцевина\nлета Бабьего и осени моей.";
            Console.WriteLine(c);
            Console.ResetColor();
        }
    }
}