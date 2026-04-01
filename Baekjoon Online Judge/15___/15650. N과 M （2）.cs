class Program
{
    static readonly StreamReader reader = new(new BufferedStream(Console.OpenStandardInput(), 131072));
    static readonly StreamWriter writer = new(new BufferedStream(Console.OpenStandardOutput(), 131072));

    static void Main()
    {
        string[] numbers = reader.ReadLine()!.Split();
        int n = int.Parse(numbers[0]);
        int m = int.Parse(numbers[1]);

        int[] buffer = new int[m];

        DepthFirstSearch(n, m, 0, buffer);

        reader.Close();
        writer.Close();
    }

    static void DepthFirstSearch(int n, int m, int depth, int[] buffer)
    {
        if (depth == m)
        {
            writer.WriteLine(string.Join(' ', buffer));
            return;
        }

        int begin = depth == 0 ? 1 : buffer[depth - 1] + 1;

        for (int i = begin; i <= n; i++)
        {
            buffer[depth] = i;

            DepthFirstSearch(n, m, depth + 1, buffer);
        }
    }
}
