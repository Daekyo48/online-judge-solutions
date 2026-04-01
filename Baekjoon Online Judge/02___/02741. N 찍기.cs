class Program
{
    static readonly StreamReader reader = new(new BufferedStream(Console.OpenStandardInput(), 131072));
    static readonly StreamWriter writer = new(new BufferedStream(Console.OpenStandardOutput(), 131072));

    static void Main()
    {
        int n = int.Parse(reader.ReadLine()!);

        for (int i = 1; i <= n; i++)
        {
            writer.WriteLine(i);
        }

        reader.Close();
        writer.Close();
    }
}
