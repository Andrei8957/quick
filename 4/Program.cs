namespace _4
{
    internal class Program
    {

        static int comparisons = 0;
        static int swaps = 0;
        static int maxDepth = 0;

        static void Main()
        {
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            QuickSort(arr, 0, arr.Length - 1, 1);

            Console.WriteLine(string.Join(" ", arr));
            Console.WriteLine($"Брой сравнения: {comparisons}");
            Console.WriteLine($"Брой размествания: {swaps}");
            Console.WriteLine($"Дълбочина на рекурсията: {maxDepth}");
        }

        static void QuickSort(int[] arr, int left, int right, int depth)
        {
            if (depth > maxDepth) maxDepth = depth;
            if (left >= right) return;

            int pivot = arr[left + (right - left) / 2];
            int index = Partition(arr, left, right, pivot);

            QuickSort(arr, left, index - 1, depth + 1);
            QuickSort(arr, index, right, depth + 1);
        }

        static int Partition(int[] arr, int left, int right, int pivot)
        {
            while (left <= right)
            {
                while (arr[left] < pivot)
                {
                    comparisons++;
                    left++;
                }
                comparisons++;

                while (arr[right] > pivot)
                {
                    comparisons++;
                    right--;
                }
                comparisons++;

                if (left <= right)
                {
                    int temp = arr[left];
                    arr[left] = arr[right];
                    arr[right] = temp;
                    swaps++;
                    left++;
                    right--;
                }
            }
            return left;
        }
    }
}
