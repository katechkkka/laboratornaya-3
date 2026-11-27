using System;
using System.Diagnostics;

namespace лаба3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool inProgram = true;
            {
                while (inProgram)
                {

                    Console.Clear();
                    Console.WriteLine("Меню");
                    Console.WriteLine("1. Отгадай ответ");
                    Console.WriteLine("2. Об авторе");
                    Console.WriteLine("3. Сортировка массива");
                    Console.WriteLine("4. Выход");
                    Console.Write("Выберите один из пунктов для продолжения: ");
                    int menuChoice = ReadInt();
                    switch (menuChoice)
                    {
                        case 1:
                            Play();
                            break;

                        case 2:
                            AboutAuthor();
                            break;
                        case 3:
                            SortArray();
                            break;
                        case 4:
                            inProgram=Exit();
                            break;

                        default:
                            Console.WriteLine("Введите число от 1 до 4.");
                            Console.ReadKey();
                            break;

                    }
                }
            }
        }
        static void AboutAuthor()
        {
            Console.Clear();
            Console.WriteLine("Об авторе");
            Console.WriteLine("ФИО: Плугатырь Екатерина Александровна");
            Console.WriteLine("Группа: 6104-090301D");
            Console.ReadKey();
        }
        static int ReadInt()
        {
            int number;
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Введите число: ");
            }
            return number;
        }
        static double ReadDouble() 
        {
            double number;
            while (!double.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Вы ввели не число. Повторите попытку: ");
            }
            return number;
        }
        static void Play()
        {
            Console.Clear();
            Console.WriteLine("Игра: отгадай ответ");
            Console.WriteLine("Формула: f(a,b)=PI(log(pow(b,5))/(sin(a)+1))");
            Console.WriteLine("Условия: b>0 и sin(a)!=-1");
            const double PI = Math.PI;
            Console.Write("Введите a: ");
            double a = ReadDouble();
            a = a * (180 / PI);
            while (Math.Sin(a) == -1)
            {
                Console.Write("Введите другое число: ");
                a = ReadDouble();
            }

            Console.Write("Введите целое число b: ");
            int b = ReadInt();
            while (b<=0)
            {
                Console.Write("Введите другое число: ");
                b = ReadInt();
            }
            double result = PI * (Math.Log(Math.Pow(b, 5)) / (Math.Sin(a)) + 1);
            int count = 3;
            bool correct = false;
            while (!correct && count > 0)
            {
                result = PI * (Math.Log(Math.Pow(b, 5)) / (Math.Sin(a) + 1));
                Console.Write("Введите предполагаемый результат: ");
                double res = ReadDouble();
                if (result == res)
                {
                    Console.WriteLine("Вы победили! Поздравляю!");
                    correct = true;
                }
                else
                {
                    Console.WriteLine("Ответ неверный!");
                    count -= 1;
                    if (count > 0)
                        Console.WriteLine($"Осталось попыток: {count}");
                }
            }

            if (!correct)
            {
                Console.WriteLine($"Ха-ха-ха! Вы проиграли! Правильный ответ: {Math.Round(result, 2)}");
                Console.ReadKey();
            }
        }
        static void SortArray()
        {
            Console.Clear();
            Console.WriteLine("Сортировка массива");
            int n = ReadArrayLen();
            int[] array = CreateArray(n);
            int[] bubbleArrray = CopyArray(array);
            int[] insertionArrray = CopyArray(array);

            Console.Write("Исходный массив: ");
            PrintArray(array);
            Stopwatch sw = new Stopwatch();
            Console.WriteLine();

            Console.Write("Сортировка по методу пузырька: ");
            sw.Start();
            BubbleSort(bubbleArrray);
            sw.Stop();
            long timeBubble = sw.ElapsedTicks;
            PrintArray(bubbleArrray);
            Console.WriteLine($"Затрачено времени: {timeBubble}");
            Console.WriteLine();
            Console.Write("Сортировка вставкой: ");
            sw.Restart();
            InsertionSort(insertionArrray);
            sw.Stop();
            long timeInsertion = sw.ElapsedTicks;
            PrintArray(insertionArrray);
            Console.WriteLine($"Затрачено времени: {timeInsertion}");
            Console.WriteLine($"Разница между сортировкой вставкой и сортировкой пузырьком: {timeInsertion-timeBubble}");
            Console.ReadKey();
        }
        static int[] InsertionSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int key=array[i];
                int j = i - 1;
                while (j >= 0 && array[j] > key)
                {
                    array[j+1]=array[j];
                    j--;
                }
                array[j+1]=key;
            }
            return array;
        }
        static int[] BubbleSort(int[] array)
        {
            for (int i = 0; i<array.Length-1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int temp=array[j];
                        array[j]=array[j+1];
                        array[j+1]=temp;
                    }
                        
                }
            }
            return array;
        }
        static void PrintArray(int[] array)
        {
            for (int i = 0; i<array.Length; i++)
            {
                Console.Write(array[i]+" ");
            }
            Console.WriteLine();
        }

        static int[] CopyArray(int[] array)
        {
            int[] copy = new int[array.Length];
            Array.Copy(array,copy, array.Length);
            return copy;
        }

        static int[] CreateArray(int n)
        {
            int[] array = new int[n];
            Random random = new Random();
            for (int i = 0; i< n; i++)
            {
                array[i]=random.Next(0,100);
            }
            return array;
        }

        static int ReadArrayLen()
        {
            Console.Write("Введите длину массива от 1 до 10: ");
            int n=ReadInt();
            while (n<1 || n > 10)
            {
                if (n > 10)
                {
                    Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                }
                Console.Write("Введите число от 1 до 10: ");
                n=ReadInt();
            }
            return n;
        }

        static bool Exit()
        {
            Console.Clear();
            Console.Write("Вы уверены, что хотите выйти? Введите д, если да и н, если нет: ");
            char exit;
            while (!char.TryParse(Console.ReadLine(), out exit) || (exit != 'д' && exit != 'н'))
            {
                Console.WriteLine("Введите д/н");
            }

            if (exit == 'д')
                return false;
            return true;
            
        }

    }
}
