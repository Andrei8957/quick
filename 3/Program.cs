namespace _3
{
    internal class Program
    {
        static void Main()
        {
            string[] arr = Console.ReadLine().Split();
            QuickSort(arr, 0, arr.Length - 1);
            Console.WriteLine(string.Join(" ", arr));
        }

        static void QuickSort(string[] arr, int left, int right)
        {
            if (left >= right) return;

            string pivot = arr[left + (right - left) / 2];
            int index = Partition(arr, left, right, pivot);

            QuickSort(arr, left, index - 1);
            QuickSort(arr, index, right);
        }

        static int Partition(string[] arr, int left, int right, string pivot)
        {
            while (left <= right)
            {
                while (arr[left].CompareTo(pivot) < 0) left++;
                while (arr[right].CompareTo(pivot) > 0) right--;

                if (left <= right)
                {
                    string temp = arr[left];
                    arr[left] = arr[right];
                    arr[right] = temp;
                    left++;
                    right--;
                }
            }
            return left;
        }
    }
}
