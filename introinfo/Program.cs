using System.Diagnostics;

namespace introinfo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sizes = { 1000, 5000, 10000 };

            for (int s = 0; s < sizes.Length; s++)
            {
                int size = sizes[s];

                int[] array1 = GenerateArray(size);
                int[] array2 = (int[])array1.Clone();

                Console.WriteLine("\nArray size: " + size);

                
                Stopwatch sw = Stopwatch.StartNew();
                InsertionSort(array1);
                sw.Stop();
                Console.WriteLine("Insertion Sort Time: " + sw.Elapsed.TotalMilliseconds + " ms");

             
                sw.Restart();
                SelectionSort(array2);
                sw.Stop();
                Console.WriteLine("Selection Sort Time: " + sw.Elapsed.TotalMilliseconds + " ms");
            }
            static void InsertionSort(int[] arr)
            {
                for (int i = 1; i < arr.Length; i++)
                {
                    int key = arr[i];
                    int j = i - 1;

                    for (; j >= 0 && arr[j] > key; j--)
                    {
                        arr[j + 1] = arr[j];
                    }

                    arr[j + 1] = key;
                }
            }

       
            static void SelectionSort(int[] arr)
            {
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    int minIndex = i;

                    for (int j = i + 1; j < arr.Length; j++)
                    {
                        if (arr[j] < arr[minIndex])
                        {
                            minIndex = j;
                        }
                    }

                    int temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }
            }

          
            static int[] GenerateArray(int size)
            {
                Random rand = new Random();
                int[] arr = new int[size];

                for (int i = 0; i < size; i++)
                {
                    arr[i] = rand.Next(0, 100000);
                }

                return arr;
            }
        }
    }
}
