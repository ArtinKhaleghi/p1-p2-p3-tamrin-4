using System;
using System.Globalization;

class Program
{
    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine("ورودی نامعتبر. دوباره تلاش کنید.");
                continue;
            }

            input = input.Trim();

            input = input.Replace(',', '.');

            if (double.TryParse(input, NumberStyles.Float | NumberStyles.AllowThousands,
                                CultureInfo.InvariantCulture, out double value))
            {
                return value;
            }

            Console.WriteLine("عدد نامعتبر است. مثال صحیح: 4.5 یا 4,5");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("مختصات نقطه P1 را وارد کنید:");
        double x1 = ReadDouble("x1 = ");
        double y1 = ReadDouble("y1 = ");

        Console.WriteLine("مختصات نقطه P2 را وارد کنید:");
        double x2 = ReadDouble("x2 = ");
        double y2 = ReadDouble("y2 = ");

        Console.WriteLine("مختصات نقطه P3 را وارد کنید:");
        double x3 = ReadDouble("x3 = ");
        double y3 = ReadDouble("y3 = ");

        double lhs = (y2 - y1) * (x3 - x1);
        double rhs = (y3 - y1) * (x2 - x1);

        double tolerance = 1e-9;

        if (Math.Abs(lhs - rhs) < tolerance)
            Console.WriteLine("✅ نقطه P3 روی خطی که از P1 و P2 می‌گذرد قرار darad.");
        else
            Console.WriteLine("❌ نقطه P3 روی آن خط قرار nadard.");

        Console.WriteLine("برای خروج کلیدی بزنید...");
        Console.ReadKey();
    }
}