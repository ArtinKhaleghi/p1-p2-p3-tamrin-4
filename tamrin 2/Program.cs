using System;

class Program
{
    static void Main()
    {
        Console.Write("enter your first number : ");
        string? input = Console.ReadLine();

        int n = Convert.ToInt32(input);

        Console.Write("enter your second number: ");
        string? input2 = Console.ReadLine();

        int m = Convert.ToInt32(input2);

        if (n > m)
        {
            int t = n;
            n = m;
            m = t;
        }

        if (n < 2) n = 2;

        Console.WriteLine("aval numbers betwin your first and second number:", n, m);

        for (int i = n; i <= m; i++)
        {
            int p = 1;

            for (int k = 2; k * k <= i; k++)
            {
                if (i % k == 0)
                {
                    p = 0;
                    break;
                }
            }

            if (p == 1)
                Console.WriteLine(i);
        }
    }
}