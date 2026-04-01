class Program
{
    static int min = int.MaxValue;
    static int max = int.MinValue;

    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] numbers = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

        int[] operatorCounts = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

        DepthFirstSearch(n, numbers, 1, numbers[0], operatorCounts);

        Console.WriteLine(max);
        Console.WriteLine(min);
    }

    static void DepthFirstSearch(int n, int[] numbers, int depth, int accumulator, int[] operatorCounts)
    {
        if (depth == n)
        {
            min = Math.Min(accumulator, min);
            max = Math.Max(accumulator, max);
            return;
        }

        for (int i = 0; i < operatorCounts.Length; i++)
        {
            if (operatorCounts[i] == 0) continue;

            operatorCounts[i]--;

            switch (i)
            {
                case 0:
                    DepthFirstSearch(n, numbers, depth + 1, accumulator + numbers[depth], operatorCounts);
                    break;
                case 1:
                    DepthFirstSearch(n, numbers, depth + 1, accumulator - numbers[depth], operatorCounts);
                    break;
                case 2:
                    DepthFirstSearch(n, numbers, depth + 1, accumulator * numbers[depth], operatorCounts);
                    break;
                case 3:
                    DepthFirstSearch(n, numbers, depth + 1, accumulator / numbers[depth], operatorCounts);
                    break;
            }

            operatorCounts[i]++;
        }
    }
}
