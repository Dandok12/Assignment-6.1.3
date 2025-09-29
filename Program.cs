using System;

class Assignment6_1_3
{
    static void Main()
    {
        Console.WriteLine("input: ");
        string[] part = Console.ReadLine().Split(' ');
        int[] numbers = new int[part.Length];
        for (int i = 0; i < part.Length; i++)
        {
            numbers[i] = int.Parse(part[i]);
        }

        Movenumberzero(numbers);

        Console.WriteLine("After replacing: ");
        Console.WriteLine("[" + string.Join(", ", numbers) + "]");



        static void Movenumberzero(int[] numbers)
        {
            int po = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != 0)
                {
                    numbers[po] = numbers[i];
                    po++;
                }
            }

            for (int i = po; i < numbers.Length; i++)
            {
                numbers[i] = 0;
            }

        }
    }

}