using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Tasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-------------------------------------------");

            Task task1 = new Task(() =>
            {
                Console.WriteLine($"Task Start : {DateTime.Now}");
            });

            task1.Start();
            task1.Wait();

            Task task2 = Task.Factory.StartNew(() =>
            {
                Console.WriteLine($"Task.Factory.StartNew : {DateTime.Now}");
            });

            task2.Wait();

            Task task3 = Task.Run(() =>
            {
                Console.WriteLine($"Task.Run : {DateTime.Now}");
            });

            task3.Wait();

            Console.WriteLine("-------------------------------------------");

            Console.WriteLine("\nPrime numbers from 0 to 1000 :");

            Task primeTask = Task.Run(() =>
            {
                for (int i = 2; i <= 1000; i++)
                {
                    bool isPrime = true;

                    for (int j = 2; j <= Math.Sqrt(i); j++)
                    {
                        if (i % j == 0)
                        {
                            isPrime = false;
                            break;
                        }
                    }

                    if (isPrime)
                        Console.Write(i + " ");
                }
            });

            primeTask.Wait();


            Console.WriteLine("\n------------------------------------------");

            Console.WriteLine("\n\nEnter start : ");
            int start = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter end : ");
            int end = int.Parse(Console.ReadLine()!);

            int count = 0;

            Task taskPrimeRange = Task.Run(() =>
            {
                for (int i = start; i <= end; i++)
                {
                    bool isPrime = true;

                    if (i < 2)
                        isPrime = false;

                    for (int j = 2; j <= Math.Sqrt(i); j++)
                    {
                        if (i % j == 0)
                        {
                            isPrime = false;
                            break;
                        }
                    }

                    if (isPrime)
                    {
                        Console.Write(i + " ");
                        count++;
                    }
                }
            });

            taskPrimeRange.Wait();

            Console.WriteLine($"\nCount = {count}");


            Console.WriteLine("------------------------------------------");

            int[] arr = { 4, 7, 2, 9, 1, 5 };

            Task<int> minTask = Task.Run(() =>
            {
                return arr.Min();
            });

            Task<int> maxTask = Task.Run(() =>
            {
                return arr.Max();
            });

            Task<double> avgTask = Task.Run(() =>
            {
                return arr.Average();
            });

            Task<int> sumTask = Task.Run(() =>
            {
                return arr.Sum();
            });

            Task.WaitAll(minTask, maxTask, avgTask, sumTask);

            Console.WriteLine("\nArray tasks :");

            Console.WriteLine($"Min : {minTask.Result}");
            Console.WriteLine($"Max : {maxTask.Result}");
            Console.WriteLine($"Average : {avgTask.Result}");
            Console.WriteLine($"Sum : {sumTask.Result}");


            Console.WriteLine("------------------------------------------");

            int[] numbers = { 5, 2, 8, 2, 1, 5, 9, 8, 3 };

            int[] uniqueArray = new int[0];
            int[] sortedArray = new int[0];

            Task removeTask = Task.Run(() =>
            {
                uniqueArray = numbers.Distinct().ToArray();

                Console.WriteLine("\nArray without duplicates :");

                foreach (int item in uniqueArray)
                    Console.Write(item + " ");
            });

            Task sortTask = removeTask.ContinueWith((t) =>
            {
                sortedArray = uniqueArray.OrderBy(x => x).ToArray();

                Console.WriteLine("\nSorted array :");

                foreach (int item in sortedArray)
                    Console.Write(item + " ");
            });

            Task searchTask = sortTask.ContinueWith((t) =>
            {
                Console.WriteLine("\nEnter number for binary search : ");

                int value = int.Parse(Console.ReadLine()!);

                int index = Array.BinarySearch(sortedArray, value);

                if (index >= 0)
                    Console.WriteLine($"Element found. Index = {index}");
                else
                    Console.WriteLine("Element not found");
            });

            searchTask.Wait();
        }
    }
}

