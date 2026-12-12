class Program
{
    static void Main()
    {
        int wireCount = int.Parse(Console.ReadLine());
        
        (int positionA, int positionB)[] wires = new (int, int)[wireCount];
 
        for (int i = 0; i < wireCount; i++)
        {
            string[] wire = Console.ReadLine().Split();

            wires[i] = (int.Parse(wire[0]), int.Parse(wire[1]));
        }

        Array.Sort(wires);

        int[] table = new int[wireCount];
        int maxLength = 0;

        for (int i = 0; i < wireCount; i++)
        {
            table[i] = 1;

            for (int j = 0; j < i; j++)
            {
                if (wires[i].positionB > wires[j].positionB)
                {
                    table[i] = Math.Max(table[i], table[j] + 1);
                }
            }

            maxLength = Math.Max(table[i], maxLength);
        }

        Console.WriteLine(wireCount - maxLength);
    }
}