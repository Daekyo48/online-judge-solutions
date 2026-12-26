class Program
{
    static readonly StreamReader reader = new(new BufferedStream(Console.OpenStandardInput(), 131072));
    static readonly StreamWriter writer = new(new BufferedStream(Console.OpenStandardOutput(), 131072));

    static void Main()
    {
        string[] inputs = reader.ReadLine().Split();
        int n = int.Parse(inputs[0]);
        int m = int.Parse(inputs[1]);

        int[,] prefixSums = new int[n + 1, n + 1];

        for (int i = 1; i <= n; i++)
        {
            string[] numbers = reader.ReadLine().Split();

            for (int j = 1; j <= n; j++)
            {
                prefixSums[i, j] = prefixSums[i - 1, j]
                    + prefixSums[i, j - 1]
                    - prefixSums[i - 1, j - 1]
                    + int.Parse(numbers[j - 1]);
            }
        }

        for (int i = 0; i < m; i++)
        {
            string[] range = reader.ReadLine().Split();
            (int x, int y) begin = (int.Parse(range[0]), int.Parse(range[1]));
            (int x, int y) end = (int.Parse(range[2]), int.Parse(range[3]));

            int rangeSum = prefixSums[end.x, end.y]
                - prefixSums[begin.x - 1, end.y]
                - prefixSums[end.x, begin.y - 1]
                + prefixSums[begin.x - 1, begin.y - 1];

            writer.WriteLine(rangeSum);
        }

        reader.Close();
        writer.Close();
    }
}
