//задание 1 
//1.1
//using static System.Runtime.InteropServices.JavaScript.JSType;

//void n1() => Console.WriteLine(1);
//n1();
//void n2() => Console.WriteLine("Привет");
//n2();
//void n3() => Console.WriteLine();
//n3();
//void n4() => Console.WriteLine(true);
//n4();
//1.2
//void ShowWelcomeMessage() => Console.WriteLine(); // без параметров
//ShowWelcomeMessage();
//1.3
//Метод вызовет ошибку компиляции
//1.4
//void PrintNumber(int number) мметод с параметрами
//1.5


//Задание 2 
//Console.WriteLine("Введите ваше имя");
//string name = Console.ReadLine();
//void GreetUser() => Console.WriteLine($"Привет,{name}! Добро пожаловать в программу!");
//GreetUser();


//Задание 3
//Console.WriteLine("первое число");
//int n1 = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("второе число");
//int n2 = Convert.ToInt32(Console.ReadLine());
//void AddNumbers() => Console.WriteLine($"Сумма: {n1 + n2}");
//AddNumbers();


//Задание 4
//Console.WriteLine("Введите число:");
//int number = Convert.ToInt32(Console.ReadLine());

//void IsEven(int n)
//{
//    if (n % 2 == 0)
//    {
//        Console.WriteLine(true);
//    }
//    else
//    {
//        Console.WriteLine(false);
//    }
//}
//IsEven(number);


//Задание 5
//int[] N = { 5, 12, 3, 8, 19, 1 };
//void FindMax(int[] numbers) 
//{ 
//    int max = numbers[0];

//    for (int i = 1; i < numbers.Length; i++)
//    {
//        if (numbers[i] > max)
//        {
//            max = numbers[i];
//        }
//    }
//    Console.WriteLine("Максимальное число: " + max);
//}
//FindMax(N);


//Задание 6
//Console.WriteLine("Введите градус");
//int C = Convert.ToInt32(Console.ReadLine());
//void ConvertCelsiusToFahrenheit() => Console.WriteLine($"градусы Цельсия в Фаренгейты {C * 9/5 +32 }");
//ConvertCelsiusToFahrenheit();


//Задание 7
//Console.WriteLine("Введите слово на английском: ");
//string text = Console.ReadLine();
//int c = 0;
//void CountVowels()
//{
//    foreach (char t in text)
//    {
//        switch (char.ToLower(t))
//        {
//            case 'a':
//            case 'e':
//            case 'i':
//            case 'o':
//            case 'u':
//                c++;
//                break;

//        }
//    }
//    Console.WriteLine($"Количество гласных букв: {c}");
//}
//CountVowels();


//Задание 8
//Console.Write("Длина строки: ");
//string s = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
//Random rand = new Random();
//string password = "";
//string GeneratePassword(int l)
//{
//    for (int i = 0; i < l; i++)
//    {
//        int index = rand.Next(s.Length);
//        password += s[index];
//    }

//    return password;
//}
//Console.Write(GeneratePassword(Convert.ToInt32(Console.ReadLine())));


//Задание 9
//string text = "Лёша на полке клопа нашёл";
//bool IsPalindrome(string s)
//{
//    string clean = "";
//    for (int i = 0; i < s.Length; i++)
//    {
//        if (char.IsLetter(s[i]))
//        {
//            clean += char.ToLower(s[i]);
//        }
//    }

//    int left = 0;
//    int right = clean.Length - 1;

//    while (left < right)
//    {
//        if (clean[left] != clean[right])
//            return false;
//        left++;
//        right--;
//    }

//    return true;
//}
//bool result = IsPalindrome(text);
//Console.WriteLine(result);



//Задание 10
//int[] ReverseArray(int[] a)
//{
//    int[] result = new int[a.Length];
//    int c = 0;
//    for (int i = a.Length - 1; i >= 0; i--)
//    {
//        result[c] = a[i];
//        c++;
//    }
//    return result;
//}
//int[] original = { 1, 2, 3, 4, 5 };
//int[] reversed = ReverseArray(original);

//foreach (int item in reversed)
//{
//    Console.Write($"{item}, ");
//}
//Console.WriteLine();



//Задание 11
//Console.WriteLine("Выберите операцию:");
//Console.WriteLine("1. Сложение");
//Console.WriteLine("2. Вычитание");
//Console.WriteLine("3. Умножение");
//Console.WriteLine("4. Деление");

//int choice = Convert.ToInt32(Console.ReadLine());
//Console.Write("Введите первое число: ");
//double a = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите второе число: ");
//double b = Convert.ToDouble(Console.ReadLine());

//double result = 0;

//switch (choice)
//{
//    case 1:
//        result = Add(a, b);
//        break;
//    case 2:
//        result = Subtract(a, b);
//        break;
//    case 3:
//        result = Multiply(a, b);
//        break;
//    case 4:
//        result = Divide(a, b);
//        break;
//    default:
//        Console.WriteLine("Неверный выбор.");
//        return;
//}

//Console.WriteLine("Результат: " + result);


//double Add(double x, double y)
//{
//    return x + y;
//}

//double Subtract(double x, double y)
//{
//    return x - y;
//}

//double Multiply(double x, double y)
//{
//    return x * y;
//}

//double Divide(double x, double y)
//{
//    if (y == 0)
//    {
//        Console.WriteLine("Ошибка: деление на ноль!");
//        return 0;
//    }
//    return x / y;
//}



//Задание 12
//int n = 30;
//PrintPrimesUpTo(n);
//    static bool IsPrime(int number)
//{
//    if (number < 2)
//        return false;

//    for (int i = 2; i * i <= number; i++)
//    {
//        if (number % i == 0)
//            return false;
//    }

//    return true;
//}

//static void PrintPrimesUpTo(int n)
//{
//    for (int i = 2; i <= n; i++)
//    {
//        if (IsPrime(i))
//        {
//            Console.Write(i + " ");
//        }
//    }
//    Console.WriteLine();
//}