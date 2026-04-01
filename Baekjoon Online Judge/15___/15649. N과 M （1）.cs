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
        bool[] visited = new bool[n];

        DepthFirstSearch(n, m, 0, buffer, visited);

        reader.Close();
        writer.Close();
    }

    static void DepthFirstSearch(int n, int m, int depth, int[] buffer, bool[] visited)
    {
        if (depth == m)
        {
            writer.WriteLine(string.Join(' ', buffer));
            return;
        }

        for (int i = 0; i < n; i++)
        {
            if (visited[i]) continue;

            buffer[depth] = i + 1;
            visited[i] = true;

            DepthFirstSearch(n, m, depth + 1, buffer, visited);

            visited[i] = false;
        }
    }
}
