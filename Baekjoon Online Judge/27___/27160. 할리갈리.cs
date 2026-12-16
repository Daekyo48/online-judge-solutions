class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());

        Dictionary<string, int> fruitToCount = new();

        for (int i = 0; i < n; i++)
        {
            string[] inputs = Console.ReadLine().Split();
            string s = inputs[0];
            int x = int.Parse(inputs[1]);

            fruitToCount[s] = fruitToCount.GetValueOrDefault(s) + x;
        }

        foreach (int count in fruitToCount.Values)
        {
            if (count == 5)
            {
                Console.WriteLine("YES");
                return;
            }
        }

        Console.WriteLine("NO");
    }
}
