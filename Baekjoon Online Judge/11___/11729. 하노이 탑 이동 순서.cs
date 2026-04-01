class Program
{
    static readonly StreamReader reader = new(new BufferedStream(Console.OpenStandardInput(), 131072));
    static readonly StreamWriter writer = new(new BufferedStream(Console.OpenStandardOutput(), 131072));

    static void Main()
    {
        int n = int.Parse(reader.ReadLine()!);

        writer.WriteLine((1 << n) - 1);

        TowerOfHanoi(n, 1, 3);

        reader.Close();
        writer.Close();
    }

    static void TowerOfHanoi(int count, int source, int destination)
    {
        if (count == 0) return;

        int auxiliary = 6 - source - destination;

        TowerOfHanoi(count - 1, source, auxiliary);

        writer.WriteLine($"{source} {destination}");

        TowerOfHanoi(count - 1, auxiliary, destination);
    }
}
