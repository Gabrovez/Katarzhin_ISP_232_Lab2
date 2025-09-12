namespace Helloworld
{
    class Programm
    {
        static int health = 100;  // Объявляем переменную health (здоровье) и задаём базовое значение 100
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
            //int n1 = Convert.ToInt32(Console.ReadLine());
            //int n2 = Convert.ToInt32(Console.ReadLine());
            //string oper = Console.ReadLine();
            //switch (oper)
            //{
            //    case "+":
            //        Console.WriteLine($"{n1} + {n2} = {n1 + n2}");
            //        break;
            //    case "-":
            //        Console.WriteLine($"{n1} - {n2} = {n1 - n2}");
            //        break;
            //    case "*":
            //        Console.WriteLine($"{n1} * {n2} = {n1 * n2}");
            //        break;
            //    case "/":
            //        Console.WriteLine($"{n1} / {n2} = {n1 / n2}");
            //        break;
            //Задание 7
            //Console.Write("Введите день недели (1-7): ");
            //int dn = Convert.ToInt32(Console.ReadLine());
            //switch (dn){
            //    case 1:
            //        Console.WriteLine("Понедельник");
            //        break;
            //    case 2:
            //        Console.WriteLine("Вторник");
            //        break;
            //    case 3:
            //        Console.WriteLine("Среда");
            //        break;
            //    case 4:
            //        Console.WriteLine("Четверг");
            //        break;
            //    case 5:
            //        Console.WriteLine("Пятница");
            //        break;
            //    case 6:
            //        Console.WriteLine("Суббота");
            //        break;
            //    case 7:
            //        Console.WriteLine("Воскресенье");
            //        break;
            //    default:
            //        Console.WriteLine("Ошибка: введите от 1 до 7");
            //        break;}
            //Задание 8
            //Console.Write("Введите 1 число: ");
            //double n1 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Введите 2 число: ");
            //double n2 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Введите операцию (+, -, *, /): ");
            //string oper = Console.ReadLine();
            //if (oper == "+"){
            //    Console.WriteLine($"{n1} + {n2} = {n1 + n2}");
            //}
            //else if (oper == "-"){
            //    Console.WriteLine($"{n1} - {n2} = {n1 - n2}");
            //}
            //else if (oper == "*"){
            //    Console.WriteLine($"{n1} * {n2} = {n1 * n2}");
            //}
            //else if (oper == "/"){
            //    Console.WriteLine($"{n1} / {n2} = {n1 / n2}");
            //}
            //else{
            //    Console.WriteLine("Неизвестная операция!");}
            //Задание 9
            //int l = Convert.ToInt32(Console.ReadLine());
            //switch (l){
            //    case 1:
            //        Console.WriteLine("Лёгкий");
            //        break;
            //   case 2: 
            //        Console.WriteLine("Средний");
            //        break;
            //    case 3: 
            //        Console.WriteLine("Сложный");
            //        break;
            //    default:
            //        Console.WriteLine("Пока не добавили");
            //        break;
            // }
            //Задание 10
            //Console.WriteLine($"Здоровье персонажа: {health}");// Выводим health на экран
            //TakeDamage(30);// Вызываем метод TakeDamage с параметрон 30
            //}
            //static void TakeDamage(int damage)// Метод, наносящий урон персонажу. Принимает один параметр: damage — количество урона
            //{
            //health -= damage; // Уменьшаем здоровье на количество урона
            //Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}.");// Выводим сообщение о получении урона и текущем здоровье
            //Задание 11
            //Console.Write("Введите класс персонажа: ");
            //string cсlass = Console.ReadLine().ToLower();
            //if (cсlass == "воин" || cсlass == "паладин" || cсlass == "варвар" || cсlass == "разбойник"){
            //    Console.WriteLine("Ближний боец");
            //}
            //else if (cсlass == "маг" || cсlass == "охотник" || cсlass == "жрец" || cсlass == "друид"){
            //    Console.WriteLine("Дальнобойщик");
            //}
            //else{
            //    Console.WriteLine("Неизвестный класс");
            //}
            //Задание 12
            Console.Write("Введите 1 число: ");
            int n1 = Convert.ToInt32(Console.ReadLine()); 
            Console.Write("Введите 2 число: ");
            int n2 = Convert.ToInt32(Console.ReadLine()); 
            Console.Write("Введите 3 число: ");
            int n3 = Convert.ToInt32(Console.ReadLine()); 
            int sum = 0; 
            if (n1 > 0) sum += n1; 
            if (n2 > 0) sum += n2; 
            if (n3 > 0) sum += n3; 
            Console.WriteLine($"Сумма положительных чисел: {sum}"); 
        }
    }
}