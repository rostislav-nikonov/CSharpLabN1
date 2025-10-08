using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Lab1_n1
    {

        readonly string[] arr = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };
        public int sumLastNums(int x)
        {
            int y, sum = 0;
            sum = sum + x % 10;
            y = x / 10;
            sum = sum + y % 10;
            return sum;
        }

        public bool isPositive(int x)
        {
            if (x >= 0) return true;
            else return false;
        }


        public bool isUpperCase(char x)
        {
            if (x >= 'A' && x <= 'Z')
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public bool isDivisor(int a, int b)
        {
            if ((a % b == 0) || (b % a == 0)) return true;
            else return false;
        }


        public int lastNumSum(int a, int b)
        {
            for (int i = 0; i < 4; i++)
            {
                Console.Write(a + " + " + b + " = ");
                a = (a % 10) + (b % 10);
                Console.WriteLine(a);
                if (i < 4 - 1)
                {
                    Console.Write("Введите новое второе число: ");
                    b = Convert.ToInt32(Console.ReadLine());
                    while (b < 0)
                    {
                        Console.Write("Число должно быть больше 0, повторите ввод: ");
                        b = Convert.ToInt32(Console.ReadLine());
                    }
                }
            }
            return a;
        }

        public double safeDiv(int x, int y)
          => y == 0 ? 0 : Math.Round((double)x / y, 3);


        public String makeDecision(int x, int y)
        {
            if (x > y) return (x + " > " + y);
            else if (x < y) return (x + " < " + y);
            else return (x + " == " + y);
        }


        public bool sum3(int x, int y, int z)
            => ((x + y == z) || (x + z == y) || (z + y == x));


        public String age(int x)
        {
            if (x == 11 || x == 12 || x == 13 || x == 14) return (x + " лет");
            else
            {
                switch (x % 10)
                {
                    case 1:
                        return (x + " год");
                    case 2:
                    case 3:
                    case 4:
                        return (x + " года");
                    default:
                        return (x + " лет");

                }
            }
        }


        public void printDays(String x)
        {
            try
            {
                int ind = Array.FindIndex(arr, s => s == x);
                for (int i = ind; i < 7; i++) Console.WriteLine(arr[i]);
            }
            catch
            {                
                Console.WriteLine("Это не день недели");
            }
        }

        public String reverseListNums(int x)
        {
            string s = string.Empty;
            for (int i = x; i >= 0; i--)
            {
                s = s + i.ToString() + " ";
            }
            return s;
        }


        public int pow(int x, int y)
        {
            int sum = 1;
            for (int i = 0; i < y; i++)
            {
                sum *= x;
            }
            return sum;
        }


        public bool equalNum(int x)
        {
            int n, revers, digit;
            n = x;
            revers = 0;
            while (x > 0)
            {
                digit = x % 10;
                revers = revers * 10 + digit;
                x = x / 10;
            }
            if (n == revers) return true;
            else return false;
        }


        public void leftTriangle(int x)
        {
            for (int i = 1; i < x + 1; i++)
            {
                for (int j = 0; j < i; j++) Console.Write("*");
                Console.WriteLine();
            }
        }


        public void guessGame()
        {
            bool b = true;
            int i = 0;
            Random rnd = new Random();

            Console.Write("Введите число от 0 до 9: ");

            while (b == true)
            {
                i++;
                int x = Convert.ToInt32(Console.ReadLine());
                int rand = rnd.Next(0, 10);
                if (x != rand) Console.Write("Ошибка! Вы не угадали число, попробуйте еще раз: ");
                else { b = false; Console.WriteLine("Ура! Число угадано c " + i + " попытки."); }
            }
        }

        public void SetArr(int[] arr)
        {
            int x;
            Console.WriteLine("Введите элементы массива, всего их " +  arr.Length + " элементов. Каждый элемент вводить с новой строки.");
            for (int i = 0; i < arr.Length ; i++)
            {
                x = Convert.ToInt32(Console.ReadLine());
                arr[i] = x;
            }
        }
        public void PrintArray(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();
        }

        public int findLast(int[] arr, int x)
        {
            arr.Reverse();
            int lastind = -1;
            for (int i = arr.Length - 1; i > -1; i--)
            {
                if (arr[i] == x)
                {
                    lastind = i;
                    break;
                }
            }
            return lastind;
        }

        public int[] add(int[] arr, int x, int pos)
        {
            int[] narr = new int[arr.Length + 1];
            for (int i = 0; i < narr.Length; i++)
            {
                if (i < pos)
                    narr[i] = arr[i];
                else if (i == pos)
                    narr[i] = x;
                else
                    narr[i] = arr[i - 1];
            }
            return narr;
        }


        public void reverse(int[] arr)
        {
            int left = 0;
            int right = arr.Length - 1;

            while (left < right)
            {
                int temp = arr[left];
                arr[left] = arr[right];
                arr[right] = temp;

                left++;
                right--;
            }
        }

        public int[] concat(int[] arr1, int[] arr2)
        {
            int[] result = new int[arr1.Length + arr2.Length];

            for (int i = 0; i < arr1.Length; i++)
            {
                result[i] = arr1[i];
            }

            for (int i = 0; i < arr2.Length; i++)
            {
                result[arr1.Length + i] = arr2[i];
            }

            return result;
        }

        public int[] deleteNegative(int[] arr)
        {

            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] >= 0)
                {
                    count++;
                }
            }

            int[] result = new int[count];
            int index = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] >= 0)
                {
                    result[index] = arr[i];
                    index++;
                }
            }

            return result;
        }


    }
}


