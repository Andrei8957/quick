namespace _8
{
    internal class Program
    {
        class Student
        {
            public string Name { get; set; }
            public int Grade { get; set; }
        }

        static void Main()
        {
            List<Student> students = new List<Student>
        {
            new Student { Name="Ivan", Grade=5 },
            new Student { Name="Maria", Grade=6 },
            new Student { Name="Petar", Grade=5 },
            new Student { Name="Gergana", Grade=4 }
        };

            QuickSort(students, 0, students.Count - 1);

            foreach (var s in students)
            {
                Console.WriteLine($"{s.Name} - {s.Grade}");
            }
        }

        static void QuickSort(List<Student> arr, int left, int right)
        {
            if (left >= right) return;

            Student pivot = arr[left + (right - left) / 2];
            int i = left;
            int j = right;

            while (i <= j)
            {
                while (arr[i].Grade > pivot.Grade || (arr[i].Grade == pivot.Grade && string.Compare(arr[i].Name, pivot.Name) < 0)) i++;
                while (arr[j].Grade < pivot.Grade || (arr[j].Grade == pivot.Grade && string.Compare(arr[j].Name, pivot.Name) > 0)) j--;

                if (i <= j)
                {
                    Student temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                    i++;
                    j--;
                }
            }

            QuickSort(arr, left, j);
            QuickSort(arr, i, right);
        }
    }
}
