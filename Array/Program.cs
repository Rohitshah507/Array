using System;

class Array
{
    static void Main()
    {
        // 1️⃣ Create a single-dimensional integer array containing 5 of your favorite numbers
        int[] favoriteNumbers = { 9, 3, 7, 1, 5 };

        // 2️⃣ Use Array.Sort() to sort the array in ascending order
        System.Array.Sort(favoriteNumbers);

        Console.WriteLine("Sorted Array (Ascending):");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.Write(favoriteNumbers[i] + " ");
        }

        Console.WriteLine("\n");

        // 3️⃣ Use Array.Reverse() to reverse the sorted array
        System.Array.Reverse(favoriteNumbers);

        Console.WriteLine("Reversed Array (Descending):");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.Write(favoriteNumbers[i] + " ");
        }

        Console.WriteLine("\n");

        // 4️⃣ Use Array.IndexOf() to find the position of a specific number in the array
        int searchNumber = 7;
        int position = System.Array.IndexOf(favoriteNumbers, searchNumber);

        if (position >= 0)
        {
            Console.WriteLine($"The number {searchNumber} is found at index {position}.");
        }
        else
        {
            Console.WriteLine($"The number {searchNumber} is not found in the array.");
        }
    }
}
