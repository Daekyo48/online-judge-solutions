class Program
{
    static int minDifference = int.MaxValue;

    static void Main()
    {
        int n = int.Parse(Console.ReadLine());

        int[,] s = new int[n, n];
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            string[] row = Console.ReadLine().Split();

            for (int j = 0; j < n; j++)
            {
                s[i, j] = int.Parse(row[j]);
            }
        }

        visited[0] = true;

        DepthFirstSearch(n, s, 1, 1, visited);

        Console.WriteLine(minDifference);
    }

    static void DepthFirstSearch(int n, int[,] s, int depth, int begin, bool[] visited)
    {
        if (depth == n / 2)
        {
            int startTeamStat = 0;
            int linkTeamStat = 0;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (visited[i] && visited[j])
                    {
                        startTeamStat += s[i, j] + s[j, i];
                    }
                    else if (!visited[i] && !visited[j])
                    {
                        linkTeamStat += s[i, j] + s[j, i];
                    }
                }
            }

            minDifference = Math.Min(Math.Abs(startTeamStat - linkTeamStat), minDifference);
            return;
        }

        for (int i = begin; i < n; i++)
        {
            visited[i] = true;

            DepthFirstSearch(n, s, depth + 1, i + 1, visited);

            visited[i] = false;
        }
    }
}
