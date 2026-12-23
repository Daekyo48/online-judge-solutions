class Program
{
    static readonly StreamReader reader = new(new BufferedStream(Console.OpenStandardInput(), 131072));
    static readonly StreamWriter writer = new(new BufferedStream(Console.OpenStandardOutput(), 131072));

    static void Main()
    {
        string s = reader.ReadLine();
        int q = int.Parse(reader.ReadLine());

        int[,] prefixSums = new int[26, s.Length + 1];

        for (int i = 0; i < 26; i++)
        { 
            for (int j = 1; j <= s.Length; j++)
            {
                prefixSums[i, j] = prefixSums[i, j - 1];

                if (i == s[j - 1] - 'a')
                {
                    prefixSums[i, j]++;
                }
            }
        }

        for (int i = 0; i < q; i++)
        {
            string[] inputs = reader.ReadLine().Split();
            char alpha = char.Parse(inputs[0]);
            int l = int.Parse(inputs[1]);
            int r = int.Parse(inputs[2]);

            int alphabetIndex = alpha - 'a';

            writer.WriteLine(prefixSums[alphabetIndex, r + 1] - prefixSums[alphabetIndex, l]);
        }

        reader.Close();
        writer.Close();
    }
}
