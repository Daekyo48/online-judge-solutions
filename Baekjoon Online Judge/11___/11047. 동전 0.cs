class Program
{
    static void Main()
    {
        string[] inputs = Console.ReadLine().Split();
        int n = int.Parse(inputs[0]);
        int k = int.Parse(inputs[1]);

        int[] a = new int[n];

        for (int i = 0; i < n; i++)
        {
            a[i] = int.Parse(Console.ReadLine());
        }

        int coinCount = 0;

        for (int i = 1; i <= n; i++)
        {
            coinCount += k / a[^i];
            k %= a[^i];

            if (k == 0) break;
        }

        Console.WriteLine(coinCount);
    }
}
