using System.Diagnostics;

namespace _10
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Въведи брой елементи (N): ");
            int n = int.Parse(Console.ReadLine());

            int[] original = new int[n];
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                original[i] = rnd.Next(1, 1000000);
            }

            int[] quickArray = (int[])original.Clone();
            int[] mergeArray = (int[])original.Clone();

            Stopwatch sw = new Stopwatch();

            sw.Start();
            QuickSort(quickArray, 0, quickArray.Length - 1);
            sw.Stop();
            long quickTime = sw.ElapsedMilliseconds;

            sw.Restart();
            MergeSort(mergeArray, 0, mergeArray.Length - 1);
            sw.Stop();
            long mergeTime = sw.ElapsedMilliseconds;

            Console.WriteLine("\nСравнителна таблица:");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"| Алгоритъм | Време за изпълнение   |");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"| QuickSort | {quickTime,15} ms |");
            Console.WriteLine($"| MergeSort | {mergeTime,15} ms |");
            Console.WriteLine("-------------------------------------");
        }

        static void QuickSort(int[] arr, int left, int right)
        {
            if (left >= right) return;

            int pivot = arr[(left + right) / 2];
            int index = Partition(arr, left, right, pivot);

            QuickSort(arr, left, index - 1);
            QuickSort(arr, index, right);
        }

        static int Partition(int[] arr, int left, int right, int pivot)
        {
            while (left <= right)
            {
                while (arr[left] < pivot) left++;
                while (arr[right] > pivot) right--;

                if (left <= right)
                {
                    (arr[left], arr[right]) = (arr[right], arr[left]);
                    left++;
                    right--;
                }
            }
            return left;
        }

        static void MergeSort(int[] arr, int left, int right)
        {
            if (left >= right) return;

            int mid = (left + right) / 2;

            MergeSort(arr, left, mid);
            MergeSort(arr, mid + 1, right);

            Merge(arr, left, mid, right);
        }

        static void Merge(int[] arr, int left, int mid, int right)
        {
            int[] temp = new int[right - left + 1];
            int i = left;
            int j = mid + 1;
            int k = 0;

            while (i <= mid && j <= right)
            {
                if (arr[i] <= arr[j])
                {
                    temp[k++] = arr[i++];
                }
                else
                {
                    temp[k++] = arr[j++];
                }
            }

            while (i <= mid) temp[k++] = arr[i++];
            while (j <= right) temp[k++] = arr[j++];

            for (i = 0; i < temp.Length; i++)
            {
                arr[left + i] = temp[i];
            }
        }
    }
}
