using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Lab_1_Romanov_K_S_Bpi_24_01
{
    class Program
    {
        #region Validate
        public static int validateInt(string mesg, bool flag, bool flag2)
        {
            Console.WriteLine(mesg);
            bool flag1 = false;
            int num = 0;
            while (!flag1)
            {
                try
                {
                    if (flag == false)
                    {
                        num = int.Parse(Console.ReadLine());
                        if (num > 0)
                            flag1 = true;
                        else
                            Console.WriteLine("Число должно быть больше 0");
                    }
                    else if (flag2 == false)
                    {
                        num = int.Parse(Console.ReadLine());
                        if ((num > 0) && num <= 2)
                            flag1 = true;
                        else
                            Console.WriteLine("Число должно быть больше 0 и не превышать 2");
                    }
                    else
                    {
                        num = int.Parse(Console.ReadLine());
                        flag1 = true;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            return num;

        }
        #endregion
        #region RandomGenerate
        static int[] GenerateArray(int size, int a, int b)
        {
            int[] m = new int[size];
            Random rand = new Random();
            for (int i = 0; i < size; i++)
                m[i] = rand.Next(a, b);
            return m;
        }
        #endregion
        #region Print
        static void PrintArray(int[] array)
        {
            for (int i = 1; i <= array.Length; i++)
            {
                Console.Write(array[i - 1] + "\t");
                if (i % 10 == 0) Console.WriteLine();
            }
            Console.WriteLine();
        }
        #endregion
        #region Binary
        static object Binary(int[] array, int x)
        {
            int m, left = 0, right = array.Length - 1;
            object result = "не найден";
            do
            {
                m = (left + right) / 2;
                if (x > array[m])
                    left = m + 1;
                else
                    right = m - 1;
            }
            while ((array[m] != x) && (left <= right));
            if (array[m] == x)
            {
                result = m;
                return result;
            }
            else
                return result;
        }
        #endregion
        #region Interpolation
        static object Interpolation(int[] array, int target)
        {
            object result = "не найден";
            int left = 0;
            int right = array.Length - 1;

            while (array[left] <= target && array[right] >= target && left < right)
            {
                if (array[left] == array[right])
                    break;
                int middle = left + Math.Abs((target - array[left]) * (right - left)) /
                    (array[right] - array[left]);
                if (array[middle] < target)
                    left = middle + 1;

                else if (array[middle] > target)
                    right = middle - 1;

                else if (array[middle] == target)
                {
                    result = middle;
                    return result;
                }
            }
            return result;
        }
        #endregion
        #region RadixSort
        static int[] RadixSort(int[] array)
        {
            int[] negatives = new int[array.Length];
            int[] positives = new int[array.Length];
            int negCount = 0, posCount = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < 0)
                {
                    negatives[negCount++] = -array[i];
                }
                else
                {
                    positives[posCount++] = array[i];
                }
            }

            Array.Resize(ref negatives, negCount);
            Array.Resize(ref positives, posCount);

            if (negCount > 0) RadixSortPositive(negatives);
            if (posCount > 0) RadixSortPositive(positives);

            int[] result = new int[array.Length];
            int index = 0;

            for (int i = negCount - 1; i >= 0; i--)
                result[index++] = -negatives[i];

            for (int i = 0; i < posCount; i++)
                result[index++] = positives[i];

            return result;
        }

        static int[] RadixSortPositive(int[] array)
        {
            int kol = array.Length;
            int[] result = new int[kol];
            int max = array.Max();
            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                int[] output = new int[array.Length];
                int[] count = new int[10];

                for (int i = 0; i < array.Length; i++)
                {
                    int digit = array[i] / exp % 10;
                    count[digit]++;
                }


                for (int i = 1; i < 10; i++)
                    count[i] += count[i - 1];

                for (int i = array.Length - 1; i >= 0; i--)
                {
                    int digit = array[i] / exp % 10;
                    output[--count[digit]] = array[i];
                }

                for (int i = 0; i < array.Length; i++)
                    array[i] = output[i];

                result = output;
            }
            return result;
        }
        #endregion
        #region ShellSort
        public static int[] ShellSort(int[] arr)
        {
            int n = arr.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j;

                    for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                    {
                        arr[j] = arr[j - gap];
                    }

                    arr[j] = temp;
                }
            }
            return arr;
        }
        #endregion
        #region MergeSort
        static int[] MergeSort(int[] arr)
        {
            if (arr.Length <= 1) return arr;

            int mid = arr.Length / 2;

            int[] left = new int[mid];
            for (int i = 0; i < mid; i++)
                left[i] = arr[i];

            int[] right = new int[arr.Length - mid];
            for (int i = mid; i < arr.Length; i++)
                right[i - mid] = arr[i];

            left = MergeSort(left);
            right = MergeSort(right);

            return Merge(left, right);
        }
        static int[] Merge(int[] left, int[] right)
        {
            int[] result = new int[left.Length + right.Length];
            int i = 0, j = 0, k = 0;

            while (i < left.Length && j < right.Length)
                result[k++] = left[i] < right[j] ? left[i++] : right[j++];

            while (i < left.Length) result[k++] = left[i++];
            while (j < right.Length) result[k++] = right[j++];

            return result;
        }
        #endregion
        #region Switch
        static void switchNum(int num, int arraysize, int arraya, int arrayb)
        {
            int[] array = GenerateArray(arraysize, arraya, arrayb);
            Stopwatch stpwatch = new Stopwatch();
            switch (num)
            {
                case 1:
                    int vivod = validateInt("1: С выводом массива в консоль;" +
                "\n2: Без вывода массива в консоль; ", true, false);
                    if (arraya > arrayb)
                    {
                        Console.WriteLine("Пу-пу-пу, опять работать. Я тут поменял мин. и макс. число диапазона местами");
                        int arrayc = arrayb;
                        arrayb = arraya;
                        arraya = arrayc;
                    }


                    switch (vivod)
                    {
                        case 1:
                            Console.WriteLine("\nИзначальный Массив: ");
                            PrintArray(array);
                            break;
                        case 2:
                            break;
                    }

                    int[] arraysort = (int[])array.Clone();
                    Array.Sort(arraysort);
                    switch (vivod)
                    {
                        case 1:
                            Console.WriteLine("\nОтсортированный массив: ");
                            PrintArray(arraysort);
                            break;
                        case 2:
                            break;
                    }

                    int search = validateInt("Введи число, чтобы я нашел вам число в этом огромном массиве чисел", true, true);

                    stpwatch.Start();
                    Console.WriteLine("Бинарный метод");
                    object result1 = Binary(arraysort, search);
                    Console.WriteLine("Вроде нашёл: " + (result1));
                    stpwatch.Stop();

                    Console.WriteLine("Время работы: " + stpwatch.Elapsed.TotalMilliseconds.ToString() + " Мс");

                    stpwatch.Reset();
                    stpwatch.Start();
                    Console.WriteLine("Интерполяционный метод ");
                    object result2 = Interpolation(arraysort, search);
                    Console.WriteLine("И тут нашёл: " + result2);
                    stpwatch.Stop();

                    Console.WriteLine("Время работы: " + stpwatch.Elapsed.TotalMilliseconds.ToString() + " Мс");

                    Console.Write("Дело сделано");

                    break;
                case 2:
                    int[] radix_m = new int[arraysize];
                    int[] shel_m = new int[arraysize];
                    int[] mer_s = new int[arraysize];

                    Array.Copy(array, radix_m, radix_m.Length);
                    Array.Copy(array, shel_m, radix_m.Length);
                    Array.Copy(array, mer_s, radix_m.Length);

                    Console.WriteLine("Исходный массив: ");
                    PrintArray(radix_m);

                    //Radix Sort
                    stpwatch.Start();
                    int[] radix_result = RadixSort(radix_m);
                    stpwatch.Stop();
                    Console.WriteLine("Результат RadixSort: ");
                    PrintArray(radix_result);
                    Console.WriteLine("Время работы алгоритма поразраядной сортировки: " + stpwatch.Elapsed.TotalMilliseconds.ToString() + " Мс");

                    //ShellSort
                    stpwatch.Reset();
                    stpwatch.Start();
                    int[] ShellSort_result = ShellSort(shel_m);
                    stpwatch.Stop();
                    Console.WriteLine("Результат ShellSort: ");
                    PrintArray(ShellSort_result);
                    Console.WriteLine("Время работы алгоритма сортировки выбором: " + stpwatch.Elapsed.TotalMilliseconds.ToString() + " Мс");

                    //MergeSort
                    stpwatch.Reset();
                    stpwatch.Start();
                    int[] piramid_resilt = MergeSort(mer_s);
                    stpwatch.Stop();
                    Console.WriteLine("Результат MergeSort: ");
                    PrintArray(piramid_resilt);
                    Console.WriteLine("Время работы алгоритма пирамидальной сортировки: " + stpwatch.Elapsed.TotalMilliseconds.ToString() + " Мс");
                    break;
            }
        }
        #endregion
        #region Main
        static void Main()
        {
            int number = validateInt("1: Поиск числа Бинарным и Интерполяционным методом;" +
                "\n2: Сортировка методом поразрядной, Шелла, слиянием; ", true, false);
            int arraysize = validateInt("Тут нужно вроде ввести размер массива", false, true);
            int arraya = validateInt("Здесь по-моему минимальное число массива", true, true);
            int arrayb = validateInt("А туту максимальное число массива", true, true);
            switchNum(number, arraysize, arraya, arrayb);

            Console.ReadKey();
        }
        #endregion
    }
}