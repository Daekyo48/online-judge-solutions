class Program
{
    static void Main()
    {
        string[] inputs = Console.ReadLine().Split();
        int n = int.Parse(inputs[0]);
        int k = int.Parse(inputs[1]);

        string[] temperatures = Console.ReadLine().Split();

        int[] prefixSums = new int[n + 1];

        for (int i = 1; i <= n; i++)
        {
            prefixSums[i] = prefixSums[i - 1] + int.Parse(temperatures[i - 1]);
        }

        int maxSum = int.MinValue;

        for (int i = k; i <= n; i++)
        {
            int rangeSum = prefixSums[i] - prefixSums[i - k];

            maxSum = Math.Max(rangeSum, maxSum);
        }

        Console.WriteLine(maxSum);
    }
}
