class Program
{
    static readonly StreamReader reader = new(new BufferedStream(Console.OpenStandardInput(), 131072));
    static readonly StreamWriter writer = new(new BufferedStream(Console.OpenStandardOutput(), 131072));

    static void Main()
    {
        reader.ReadLine();
        int[] cards = Array.ConvertAll(reader.ReadLine()!.Split(), int.Parse);

        int m = int.Parse(reader.ReadLine()!);
        int[] numbers = Array.ConvertAll(reader.ReadLine()!.Split(), int.Parse);

        Array.Sort(cards);

        for (int i = 0; i < m; i++)
        {
            writer.Write($"{UpperBound(cards, numbers[i]) - LowerBound(cards, numbers[i])} ");
        }

        reader.Close();
        writer.Close();
    }

    static int UpperBound(int[] array, int target)
    {
        int left = 0;
        int right = array.Length - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;

            if (array[mid] <= target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return left;
    }

    static int LowerBound(int[] array, int target)
    {
        int left = 0;
        int right = array.Length - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;

            if (array[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return left;
    }
}
