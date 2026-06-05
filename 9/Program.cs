namespace _9
{
    internal class Program
    {
        static int steps = 0;

        static void Main()
        {
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            QuickSort(arr, 0, arr.Length - 1);

            Console.WriteLine($"Общ брой стъпки: {steps}");
        }

        static void QuickSort(int[] arr, int left, int right)
        {
            if (left >= right) return;

            int pivot = arr[left + (right - left) / 2];
            int i = left;
            int j = right;

            while (i <= j)
            {
                while (arr[i] < pivot) i++;
                while (arr[j] > pivot) j--;

                if (i <= j)
                {
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                    steps++;
                    Console.WriteLine(string.Join(" ", arr));
                    i++;
                    j--;
                }
            }

            QuickSort(arr, left, j);
            QuickSort(arr, i, right);
        }
    }
}
