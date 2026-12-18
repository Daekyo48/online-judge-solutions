class Program
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());

        for (int i = 0; i < t; i++)
        {
            int n = int.Parse(Console.ReadLine());
            string[] types = Console.ReadLine().Split();

            Console.WriteLine(CalculateMinDistance(n, types));
        }
    }

    static int CalculateMinDistance(int n, string[] types)
    {
        if (n > 32) return 0;

        int minDistance = int.MaxValue;

        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                for (int k = j + 1; k < n; k++)
                {
                    int distance = 0;

                    for (int l = 0; l < 4; l++)
                    {
                        distance += types[i][l] != types[j][l] ? 1 : 0;
                        distance += types[j][l] != types[k][l] ? 1 : 0;
                        distance += types[i][l] != types[k][l] ? 1 : 0;
                    }

                    if (distance == 0) return 0;

                    minDistance = Math.Min(distance, minDistance);
                }
            }
        }

        return minDistance;
    }
}