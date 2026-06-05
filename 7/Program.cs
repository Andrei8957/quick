namespace _7
{
    internal class Program
    {
        static void Main()
        {
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            QuickSort(arr);
            Console.WriteLine(string.Join(" ", arr));
        }

        static void QuickSort(int[] arr)
        {
            Stack<(int left, int right)> stack = new Stack<(int, int)>();
            stack.Push((0, arr.Length - 1));

            while (stack.Count > 0)
            {
                var (left, right) = stack.Pop();
                if (left >= right) continue;

                int pivot = arr[(left + right) / 2];
                int index = Partition(arr, left, right, pivot);

                stack.Push((left, index - 1));
                stack.Push((index, right));
            }
        }

        static int Partition(int[] arr, int left, int right, int pivot)
        {
            while (left <= right)
            {
                while (arr[left] < pivot) left++;
                while (arr[right] > pivot) right--;

                if (left <= right)
                {
                    int temp = arr[left];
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
