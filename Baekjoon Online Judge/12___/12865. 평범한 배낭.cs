class Program
{
    static void Main()
    {
        string[] inputs = Console.ReadLine().Split();
        int n = int.Parse(inputs[0]);
        int k = int.Parse(inputs[1]);

        int[,] table = new int[n + 1, k + 1];

        for (int i = 1; i <= n; i++)
        {
            string[] item = Console.ReadLine().Split();
            int w = int.Parse(item[0]);
            int v = int.Parse(item[1]);

            for (int j = 1; j <= k; j++)
            {   
                if (j < w)
                {
                    table[i, j] = table[i - 1, j];
                }
                else
                {
                    table[i, j] = Math.Max(table[i - 1, j], table[i - 1, j - w] + v);
                }
            }
        }

        Console.WriteLine(table[n, k]);
    }
}
