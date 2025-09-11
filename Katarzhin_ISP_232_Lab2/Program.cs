using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Helloworld
{
    class Programm
    {
        static void Main(string[] args)
        {
            //Задание 1
            int num = Convert.ToInt32(Console.ReadLine());
            string res = num % 2 == 0 ? $"Число {num} чётное" : $"Число {num} нечётное";
            Console.WriteLine(res);
        }

    }
}