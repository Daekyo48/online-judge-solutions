class Program
{
    static void Main()
    {
        string textA = Console.ReadLine();
        string textB = Console.ReadLine();

        int[,] table = new int[textA.Length + 1, textB.Length + 1];

        for (int i = 1; i <= textA.Length; i++)
        {
            for (int j = 1; j <= textB.Length; j++)
            {
                if (textA[i - 1] == textB[j - 1])
                {
                    table[i, j] = table[i - 1, j - 1] + 1;
                }
                else
                {
                    table[i, j] = Math.Max(table[i - 1, j], table[i, j - 1]);
                }
            }
        }

        Console.WriteLine(table[textA.Length, textB.Length]);
    }
}
