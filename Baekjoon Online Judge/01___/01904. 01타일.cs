class Program
{
    const int Modulus = 15746;

    static void Main()
    {
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine(FibonacciMod(n + 1, Modulus));
    }

    static int FibonacciMod(int n, int modulus)
    {
        if (n < 2) return n;

        int previous = 0;
        int current = 1;

        for (int i = 2; i <= n; i++)
        {
            (previous, current) = (current, (previous + current) % modulus);
        }

        return current;
    }
}
