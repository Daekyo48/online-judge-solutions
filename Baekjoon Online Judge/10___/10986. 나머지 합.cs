class Program
{
    static void Main()
    {
        string[] inputs = Console.ReadLine().Split();
        int n = int.Parse(inputs[0]);
        int m = int.Parse(inputs[1]);

        string[] a = Console.ReadLine().Split();

        int[] remainderCounts = new int[m];
        long prefixSum = 0;
        long rangeCount = 0;

        remainderCounts[0]++;

        for (int i = 0; i < n; i++)
        {
            prefixSum += long.Parse(a[i]);

            long remainder = prefixSum % m;

            rangeCount += remainderCounts[remainder];
            remainderCounts[remainder]++;
        }

        Console.WriteLine(rangeCount);
    }
}
