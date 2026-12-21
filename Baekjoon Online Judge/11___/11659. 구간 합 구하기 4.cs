class Program
{
    static readonly StreamReader reader = new(new BufferedStream(Console.OpenStandardInput(), 131072));
    static readonly StreamWriter writer = new(new BufferedStream(Console.OpenStandardOutput(), 131072));

    static void Main()
    {
        string[] inputs = reader.ReadLine().Split();
        int n = int.Parse(inputs[0]);
        int m = int.Parse(inputs[1]);

        string[] numbers = reader.ReadLine().Split();

        int[] prefixSums = new int[n + 1];

        for (int i = 1; i <= n; i++)
        {
            prefixSums[i] = prefixSums[i - 1] + int.Parse(numbers[i - 1]);
        }

        for (int i = 0; i < m; i++)
        {
            string[] range = reader.ReadLine().Split();
            int begin = int.Parse(range[0]);
            int end = int.Parse(range[1]);

            writer.WriteLine(prefixSums[end] - prefixSums[begin - 1]);
        }

        reader.Close();
        writer.Close();
    }
}
