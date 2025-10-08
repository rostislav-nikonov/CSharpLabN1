using System;
using ConsoleApp1;

internal class Program
{
    private static void Main(string[] args)
    {
        Lab1_n1 F = new Lab1_n1();
        int x, x1, x2, x3, y, ans, choose, z;
        bool b, chooseBool = true;
        string s;
        char c;

        while (chooseBool) {

            Console.Write("Выберите номер задания\n" +
                "2 -- Сумма знаков\n" +
                "4 -- Есть ли позитив\n" +
                "6 -- Большая буква\n" +
                "8 -- Делитель\n" +
                "10 -- Многократный вызов\n" +                
                "12 -- Безопасное деление\n" +
                "14 -- Строка сравнения\n" +
                "16 -- Тройная сумма\n" +
                "18 -- Возраст\n" +
                "20 -- Вывод дней недели\n" +
                "22 -- Числа наоборот\n" +
                "24 -- Степень числа\n" +
                "26 -- Одинаковость\n" +
                "28 -- Левый треугольник\n" +
                "30 -- Угадайка\n" +
                "32 -- Найти последний индекс заданного элемента в массиве\n" +
                "34 -- Вставить цифру в определенное место\n" +
                "36 -- Перевернуть массив\n" +
                "38 -- Объединение массивов\n" +
                "40 -- Удаление отрицательных чисел\n" +
                "Ваш выбор: ");
            choose = Convert.ToInt32(Console.ReadLine());

            switch (choose)
            {
                case 2:
                    
                    Console.Write("Введите целое число x (x > 9): ");
                    x = Convert.ToInt32(Console.ReadLine());

                    while (x <= 9)
                    {
                        Console.Write("Число должно быть больше 9, повторите ввод: ");
                        x = Convert.ToInt32(Console.ReadLine());
                    }

                    ans = F.sumLastNums(x);
                    Console.WriteLine(ans);
                    break;

                case 4:

                    
                    Console.Write("Введите целое число x: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    b = F.isPositive(x);
                    Console.WriteLine(b);
                    break;

                case 6:

                    Console.Write("Введите любую букву Латиницы: ");
                    c = Convert.ToChar(Console.ReadLine());
                    b = F.isUpperCase(c);
                    Console.WriteLine(b);
                    break;

                case 8:

                    
                    Console.Write("Введите первое число x1: ");
                    x1 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Введите второе число x2: ");
                    x2 = Convert.ToInt32(Console.ReadLine());
                    while (x2 == 0)
                    {
                        Console.Write("Делитель не должен быть равен 0, повторите ввод второго числа: ");
                        x2 = Convert.ToInt32(Console.ReadLine());
                    }
                    b = F.isDivisor(x1, x2);
                    Console.WriteLine(b);
                    break;

                case 10:

                    
                    Console.Write("Введите 1 число: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    while (x < 0)
                    {
                        Console.Write("Число должно быть больше или равно 0, повторите ввод: ");
                        x = Convert.ToInt32(Console.ReadLine());
                    }
                    Console.Write("Введите 2 число: ");
                    y = Convert.ToInt32(Console.ReadLine());
                    while (y < 0)
                    {
                        Console.Write("Число должно быть больше или равно 0, повторите ввод: ");
                        x = Convert.ToInt32(Console.ReadLine());
                    }

                    x3 = F.lastNumSum(x, y);
                    Console.WriteLine("Итог: " + x3);
                    break;
                

                case 12:

                    Console.WriteLine("Введите первое число: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Введите второе число: ");
                    y = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("x / y = " + F.safeDiv(x, y));
                    break;

                case 14:

                    Console.WriteLine("Введите первое число: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Введите второе число: ");
                    y = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine(F.makeDecision(x, y));
                    break;

                case 16:

                    Console.WriteLine("Введите первое число: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Введите второе число: ");
                    y = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Введите третье число: ");
                    z = Convert.ToInt32(Console.ReadLine());


                    Console.WriteLine(F.sum3(x, y, z));
                    break;


                case 18:

                    Console.WriteLine("Введите возраст: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    while (x < 0 || x > 200)                        
                    {
                        Console.Write("Столько люди не живут, попробуй задать другой возраст: ");
                        x = Convert.ToInt32(Console.ReadLine());
                    }
                    Console.WriteLine(F.age(x));
                    break;

                case 20:

                    Console.WriteLine("Введите день недели(С большой буквы)");
                    s = Convert.ToString(Console.ReadLine());
                    Console.WriteLine();
                    Console.WriteLine("Результат:");
                    F.printDays(s);
                    break;

                case 22:
                    Console.Write("Введи цифру: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    while (x < 0)
                    {
                        Console.Write("Число должно быть больше или равно 0, повторите ввод: ");
                        x = Convert.ToInt32(Console.ReadLine());
                    }
                    s = F.reverseListNums(x);
                    Console.WriteLine(s + " ");
                    break;


                case 24:
                    Console.Write("Введите число, которое надо возвести в степень: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Введите число степени: ");

                    y = Convert.ToInt32(Console.ReadLine());
                    while (y < 0)
                    {
                        Console.Write("Число должно быть больше или равно 0, повторите ввод: ");
                        y = Convert.ToInt32(Console.ReadLine());
                    }
                    Console.WriteLine(F.pow(x, y));
                    break;

                case 26:        // Проверка на первую цифру НЕ НОЛЬ                  
                    do
                    {
                        Console.Write("Введите число, которое надо проверить на палиндром: ");
                        s = Console.ReadLine();
                        if (s.StartsWith("-"))
                        {
                            s = s.Substring(1);
                        }
                        if (s.StartsWith("0") && s != "0")
                        {
                            Console.WriteLine("Число не должно начинаться с нуля!");
                        }

                    } while (s.StartsWith("0") && s != "0");

                    x = Convert.ToInt32(s);
                    Console.WriteLine(F.equalNum(x));
                    break;


                case 28:
                    Console.Write("Введите размер треугольника: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    while (x <= 0)
                    {
                        Console.Write("Число должно быть больше 0, повторите ввод: ");
                        x = Convert.ToInt32(Console.ReadLine());
                    }
                    F.leftTriangle(x);

                    break;


                case 30:
                    F.guessGame();
                    break;

                case 32:
                    int[] arr = new int[10];
                    F.SetArr(arr);
                    Console.Write("Ваш массив: ");
                    F.PrintArray(arr);

                    Console.Write("Введите элемент, индекс которого надо найти: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    int ind = F.findLast(arr, x);
                    if (ind == -1) Console.WriteLine("Массив не содержит данное число");
                    else Console.WriteLine(ind);
                    break;

                case 34:

                    int[] arr1 = new int[10];

                    F.SetArr(arr1);

                    Console.Write("Ваш массив: ");
                    F.PrintArray(arr1);

                    Console.Write("Введите позицию, на которую надо вставить число: ");
                    x = Convert.ToInt32(Console.ReadLine());
                    while (x < 0 || x > 10)
                    {
                        Console.Write("Число должно лежать в границах от 0 до 10, повторите ввод: ");
                        x = Convert.ToInt32(Console.ReadLine());
                    }
                    Console.Write("Введите число, которое надо вставить: ");
                    y = Convert.ToInt32(Console.ReadLine());

                    int[] NArr = new int[arr1.Length + 1];

                    NArr = F.add(arr1, y, x);
                    Console.Write("Массив с добавленным числом: ");
                    F.PrintArray(NArr);
                    break;

                case 36:
                    int[] arr2 = new int[10];
                    F.SetArr(arr2);

                    Console.Write("Ваш массив: ");
                    F.PrintArray(arr2);
                    F.reverse(arr2);
                    Console.Write("Перевернутый массив: ");
                    F.PrintArray(arr2);
                    break;


                case 38:
                    int[] FirstArr = new int[5];
                    F.SetArr(FirstArr);
                    Console.Write("\nПервый массив: ");
                    F.PrintArray(FirstArr);

                    int[] SecArr = new int[5];
                    F.SetArr(SecArr);
                    Console.Write("Второй массив: ");
                    F.PrintArray(SecArr);

                    int[] NewArr = new int[FirstArr.Length + SecArr.Length];

                    NewArr = F.concat(FirstArr, SecArr);
                    Console.Write("Объединенный массив: ");
                    F.PrintArray(NewArr);
                    break;

                case 40:
                    int[] NegArr = new int[10];
                    F.SetArr(NegArr);
                    Console.Write("Ваш массив: ");
                    F.PrintArray(NegArr);
                    F.deleteNegative(NegArr);
                    Console.Write("Массив без отрицательных чисел: ");
                    F.PrintArray(NegArr);
                    break;

                default:
                    Console.WriteLine("Такого задания не существует :(");
                    break;
            }

            Console.Write("Хотите выбрать новую задачу? Y/N: ");
            c = Convert.ToChar(Console.ReadLine());
            if (c != 'Y')
                {
                chooseBool = false;
            }

        }
    }
}

