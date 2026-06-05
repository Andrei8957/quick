namespace _6
{
    internal class Program
    {
        const int INSERTION_THRESHOLD = 10;

        static void Main()
        {
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            QuickSort(arr, 0, arr.Length - 1);
            Console.WriteLine(string.Join(" ", arr));
        }

        static void QuickSort(int[] arr, int left, int right)
        {
            if (right - left <= INSERTION_THRESHOLD)
            {
                InsertionSort(arr, left, right);
                return;
            }

            int pivot = arr[left + (right - left) / 2];
            int i = left;
            int j = right;

            while (i <= j)
            {
                while (arr[i] < pivot) i++;
                while (arr[j] > pivot) j--;

                if (i <= j)
                {
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                    i++;
                    j--;
                }
            }

            QuickSort(arr, left, j);
            QuickSort(arr, i, right);
        }

        static void InsertionSort(int[] arr, int left, int right)
        {
            for (int i = left + 1; i <= right; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= left && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }
    }
}
