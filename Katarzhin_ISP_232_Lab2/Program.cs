using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Helloworld
{
    class Programm
    {
        static void Main(string[] args)
        {
            //Задание 1
            //int num = Convert.ToInt32(Console.ReadLine());
            //string res = num % 2 == 0 ? $"Число {num} чётное" : $"Число {num} нечётное";
            //Console.WriteLine(res);
            //Задание 2
            Console.Write("Введите пароль: ");
            string pword = Console.ReadLine();
            Console.Write("Подтвердите пароль: ");
            string cpword = Console.ReadLine();
            Console.WriteLine(pword == cpword ? "Пароль принят" : "Пароль не принят");
        }

    }
}