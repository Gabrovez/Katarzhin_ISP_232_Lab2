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
            //Console.Write("Введите пароль: ");
            //string pword = Console.ReadLine();
            //Console.Write("Подтвердите пароль: ");
            //string cpword = Console.ReadLine();
            //Console.WriteLine(pword == cpword ? "Пароль принят" : "Пароль не принят");
            //Задание 3
            //int number = Convert.ToInt32(Console.ReadLine());
            //int fid = number / 1000;
            //int sd = (number / 100) % 10;
            //int td= (number / 10) % 10;
            //int fod = number % 10;
            //if (fid+ fod == sd - td ){
            //    Console.WriteLine("ДА");
            //}
            //else{
            //    Console.WriteLine("НЕТ");
            //}
            //Задание 4
            //int age = Convert.ToInt32(Console.ReadLine());
            //if (age >= 18){
            //    Console.WriteLine("Доступ разрешен");
            //}
            //else{
            //    Console.WriteLine("Доступ запрещен");
            //}
            //Задание 5
            //int n1 = Convert.ToInt32(Console.ReadLine());
            //int n2 = Convert.ToInt32(Console.ReadLine()); 
            //int m = n1 < n2 ? n1 : n2;
            //Console.WriteLine(m);
            //Задание 6
            int n1 = Convert.ToInt32(Console.ReadLine());
            int n2 = Convert.ToInt32(Console.ReadLine());
            string oper = Console.ReadLine();
            switch (oper)
            {
                case "+":
                    Console.WriteLine($"{n1} + {n2} = {n1 + n2}");
                    break;
                case "-":
                    Console.WriteLine($"{n1} - {n2} = {n1 - n2}");
                    break;
                case "*":
                    Console.WriteLine($"{n1} * {n2} = {n1 * n2}");
                    break;
                case "/":
                    Console.WriteLine($"{n1} / {n2} = {n1 / n2}");
                    break;
            }
        }
    }
}