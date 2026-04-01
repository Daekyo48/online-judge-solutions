class Program
{
    static int k;

    static void Main()
    {
        string[] inputs = Console.ReadLine().Split();
        int n = int.Parse(inputs[0]);
        k = int.Parse(inputs[1]);

        int[] a = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

        Console.WriteLine(FindMergeElement(a, 0, n - 1));
    }

    static int FindMergeElement(int[] array, int begin, int end)
    {
        if (begin >= end) return -1;

        int mid = (begin + end) / 2;

        int left = FindMergeElement(array, begin, mid);
        if (left != -1) return left;

        int right = FindMergeElement(array, mid + 1, end);
        if (right != -1) return right;

        int length = end - begin + 1;

        if (k > length)
        {
            k -= length;
            return -1;
        }

        Array.Sort(array, begin, length);

        return array[begin + k - 1];
    }
}
