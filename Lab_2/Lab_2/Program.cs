using System;

class Program
{
    static void Main()
    {
        int[] A = new int[20];
        int[] B = new int[20];
        int[] C = new int[20];

        Console.WriteLine("Выберите способ заполнения массивов:");
        Console.WriteLine("1 — Ввод пользователем");
        Console.WriteLine("2 — Случайные значения");
        Console.Write("Ваш выбор: ");
        int mode = int.Parse(Console.ReadLine());

        if (mode == 1)
        {
            // Ручной ввод
            Console.WriteLine("\nВведите элементы массива A:");
            FillArrayManual(A);

            Console.WriteLine("\nВведите элементы массива B:");
            FillArrayManual(B);
        }
        else if (mode == 2)
        {
            // Случайное заполнение
            Console.WriteLine("\nМассивы будут заполнены случайными значениями от 0 до 50.");
            FillArrayRandom(A);
            FillArrayRandom(B);
        }
        else
        {
            Console.WriteLine("Некорректный выбор. Завершение программы.");
            return;
        }

        // Формирование массива C — общие элементы
        int indexC = 0;

        for (int i = 0; i < 20; i++)
        {
            for (int j = 0; j < 20; j++)
            {
                if (A[i] == B[j])
                {
                    C[indexC] = A[i];
                    indexC++;
                    break;
                }
            }
        }

        // Заполнение остатка нулями
        for (int i = indexC; i < 20; i++)
        {
            C[i] = 0;
        }

        // Вывод массивов
        Console.WriteLine("\nМассив A:");
        PrintArray(A);

        Console.WriteLine("\nМассив B:");
        PrintArray(B);

        Console.WriteLine("\nМассив C (общие элементы):");
        PrintArray(C);
    }

    // Ручной ввод массива
    static void FillArrayManual(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write($"[{i}] = ");
            arr[i] = int.Parse(Console.ReadLine());
        }
    }

    // Случайное заполнение массива
    static void FillArrayRandom(int[] arr)
    {
        Random rnd = new Random();
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rnd.Next(0, 51); // диапазон 0..50
        }
    }

    // Вывод массива
    static void PrintArray(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }
}
