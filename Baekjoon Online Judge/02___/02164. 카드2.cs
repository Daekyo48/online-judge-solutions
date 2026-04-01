class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());

        int maxPower = 1;

        while (n >= maxPower * 2)
        {
            maxPower *= 2;
        }

        Console.WriteLine(n == maxPower ? n : (n - maxPower) * 2);
    }
}
