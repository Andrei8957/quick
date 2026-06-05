namespace _5
{
    internal class Program
    {
        static void Main()
        {
            List<int> list = new List<int>();
            foreach (var x in Console.ReadLine().Split())
                list.Add(int.Parse(x));

            QuickSort(list, 0, list.Count - 1);

            Console.WriteLine(string.Join(" ", list));
        }

        static void QuickSort(List<int> list, int left, int right)
        {
            if (left >= right) return;

            int pivot = list[left + (right - left) / 2];
            int i = left;
            int j = right;

            while (i <= j)
            {
                while (list[i] < pivot) i++;
                while (list[j] > pivot) j--;

                if (i <= j)
                {
                    int temp = list[i];
                    list[i] = list[j];
                    list[j] = temp;
                    i++;
                    j--;
                }
            }

            QuickSort(list, left, j);
            QuickSort(list, i, right);
        }
    }
}
