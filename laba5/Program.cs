using System;
using System.Reflection.Metadata;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            //void SayHello()
            //{
            //    Console.WriteLine("Hello");
            //}
            //void SayHello() => Console.WriteLine("Hello");
            //SayHello();
            //void lovegamt() => Console.WriteLine("Valorant");
            //Console.WriteLine($"Моя любимая игра");
            //lovegamt();
            //Console.WriteLine("Введите ваше имя: ");
            //string name = Console.ReadLine();
            //Console.WriteLine("Введите ваш язык (русский, немецкий, английский: ");
            //string lang = Console.ReadLine()!.ToLower();
            //void SayHelloRu() => Console.WriteLine($"Привет {name}!");
            //void SayHelloDe() => Console.WriteLine($"Guten Tag {name}!");
            //void SayHelloEn() => Console.WriteLine($"Hello {name}!");
            //switch (lang)
            //{
            //    case "английский": SayHelloEn(); break;
            //    case "русский": SayHelloRu(); break;
            //    case "немецкий": SayHelloDe(); break;
            //    default: Console.WriteLine("Язык не найден!"); break;
            //}
            //void Print(string mes) { Console.WriteLine(mes); }
            //Print(mes: "Привет");
            //Console.WriteLine("Как тебя зовут?");
            //Console.Write("Введите свое имя  ");
            //string name = Console.ReadLine();
            //Print(mes: $"Твое имя {name}");
            //void Sum(int x, int y)
            //{
            //    int r = x + y;
            //    Console.WriteLine($"{x} + {y} = {r}");
            //}
            //Sum(10, 20);
            //Console.WriteLine("Введите переменную x: ");
            //int x = int.Parse(Console.ReadLine());
            //Console.WriteLine("Введите переменную y: ");
            //int y = int.Parse(Console.ReadLine());
            //Sum(x, y);
            //Создание и вызов метода с параметрами
            //Console.WriteLine("Введите свое имя  ");
            //string name = Console.ReadLine();
            //Console.WriteLine("Введите возраст   ");
            //int AGE = int.Parse(Console.ReadLine());
            //void PrintPerson(string name, int AGE) { Console.WriteLine($"Имя: {name}. Возраст: {AGE}"); }
            //PrintPerson(name, AGE);
            //void Person(string name, int age = 18, string vuz = "ВФ ВОЛГУ") => Console.WriteLine($"Имя: {name} \n Возраст: {age} \n Вуз {vuz}");
            //Person(name: "Рома");
            //Person(name: "эля", age: 20);
            //Person(name: "эля", age: 20, vuz: "Мги");
            //void Person(string name, int age = 18, string vuz = "ВФ ВОЛГУ") => Console.WriteLine($"Имя: {name} \n Возраст: {age} \n Вуз {vuz}");
            //Person(age: 30, name: "эля");
            //Person(vuz: "Мги" , name: "нетимени", age: 20);
            //string GetMe()
            //{
            //    return "Hello";
            //}
            //Console.WriteLine(GetMe());
            //int Sum(int a, int b)
            //{
            //    return a + b;
            //}
            //Sum(10, 20);
            //int f = Sum(20, 30);
            //Console.WriteLine(f);
            //int num = int.Parse(Console.ReadLine());
            //void Cg(int num)
            //{
            //    if (num < 0)
            //    {
            //        Console.WriteLine("отрицательное число");
            //        return;
            //    }
            //    Console.WriteLine("положительное число");
            //}
            //Cg(num);
            //string GetMe()
            //{
            //    return "Hello";
            //}
            //string me = GetMe();
            //Console.WriteLine(me);
            //string Gq() => "heelo";
            //int Sum(int x,int y) => x + y;
            //string GetHelo()
            //{
            //    return "Hello";
            //    Console.WriteLine("После ретерна");
            //}
            //string g = GetHelo();
            //Console.WriteLine(g);
            //void PrintPer(string name, int age)
            //{
            //    if (age > 120 || age < 1)
            //    {
            //        Console.WriteLine("Недопустимый возраст");
            //        return;
            //    }
            //    Console.WriteLine($"Имя {name} Возраст {age}");
            //}
            //PrintPer(name: "Рома", age: 23);
            //PrintPer(name: "Эля", age: 1222);
            //Random rand = new Random();
            //int num = rand.Next(0, 100);
            //Console.WriteLine($"Случайное число {num}");
            //double randd = rand.NextDouble();
            //Console.WriteLine($"Случайное число {randd}");
            //void Show() => Console.WriteLine("добро пожаловать в консольный прогноз погоды!");
            //void ShowGo() => Console.WriteLine("спасибо за использования!");
            //string GetWe()
            //{
            //    string[] ew = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
            //    Random random = new Random();
            //    int index = random.Next(ew.Length);
            //    return ew[index];
            //}
            //Show();
            //string d = GetWe();
            //Console.WriteLine($"погода на сегодня {d}");
            //ShowGo();
            //int Factorial(int x)
            //{
            //    if (x == 1) return 1;
            //    return x * Factorial(x - 1);
            //}
            //int f = Factorial(x:5);
            //int f9 = Factorial(x:9);
            //Console.WriteLine($"факториал числа 5  {f}");
            //Console.WriteLine($"факториал числа 9  {f9}");
            //void Com(int[] num, int[] num2)
            //{
            //    int nums = 0;
            //    int num2s = 0;
            //    foreach (int i in num)
            //        nums += i;
            //    foreach (int i in num2)
            //        num2s += i;
            //    if (nums > num2s)
            //        Console.WriteLine("сум чисел из массива 1 б");
            //    else if (nums < num2s)
            //        Console.WriteLine("сум чисел из массива 2 б");
            //    else Console.WriteLine("сум чисел обоих массивов =");
            //}
            //int[] num = [1, 2, 3, 4];
            //int[] num2 = { 1, 2, 3, 4 , 5};
            //Com(num, num2);

            //int d = 0;
            //foreach (int i in num)
            //    d += i;
            //void Compare(int[] num1, int[] num2)
            //{
            //    int num1s = Sum(num1);
            //    int num2s = Sum(num2);
            //    if (num1s > num2s)
            //        Console.WriteLine("сум чисел из массива 1 б");
            //    else if (num1s < num2s)
            //        Console.WriteLine("сум чисел из массива 2 б");
            //    else Console.WriteLine("сум чисел обоих массивов =");
            //    return;

            //    int Sum(int[] num)
            //    {
            //        int r = 0;
            //        foreach (int i in num)
            //        {
            //            r += i;
            //            return r;
            //        }
            //    }
            //}
            //int Sume(int[] num)
            //{
            //    int limit = 0;
            //    int r = 0;
            //    foreach (int i in num)
            //    {
            //        if (IsPassed(num)) r += i;
            //    }
            //    return r;
            //    bool IsPassed(int num)
            //    {
            //        return num > limit;
            //    }
            //}
            //int[] num1 = {1, 2, 3};
            //int[] num2 = {1,2, 3, 4, 5, 7};
            //Console.WriteLine(Sume(num1));
            //Console.WriteLine(Sume(num2));
            //static bool IsPassed(int num , int lim)
            //{
            //    return num > lim;
            //}
//        }
//    }
//}