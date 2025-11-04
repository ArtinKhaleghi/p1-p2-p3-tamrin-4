using System;

class program 
{ 
static void Main() 
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("mokhtasat P1 ra vared konid");
        
        Console.WriteLine("X1 = "); 
        
        string? X1 = Console.ReadLine(); 
        
        double x1 = Convert.ToDouble(X1);

        Console.WriteLine("Y1 = ");
        
        string? Y1 = Console.ReadLine(); 
        
        double y1 = Convert.ToDouble(Y1);

        Console.WriteLine("mokhtasat P2 ra vared konid");

        Console.WriteLine("X2"); 
        
        string? X2 = Console.ReadLine();
        
        double x2 = Convert.ToDouble(X2);

        Console.WriteLine("Y2");
        
        string? Y2 = Console.ReadLine();
        
        double y2 = Convert.ToDouble(Y2);

        Console.WriteLine("mokhtasat P3 ra vared konid");

        Console.WriteLine("X3"); 
        
        string? X3 = Console.ReadLine();
        
        double x3 = Convert.ToDouble(X3);

        Console.WriteLine("Y3"); 
        
        string? Y3 = Console.ReadLine(); 
        
        double y3 = Convert.ToDouble(Y3);

        double chap = (y2 - y1) * (x3 - x1);

        double rast = (y3 - y1) * (x2 - x1);

        double toleranse = 1e-9;

        if (Math.Abs (chap - rast) < toleranse) 
        {
            Console.WriteLine("P3 rooye khatty ke az P1 va P2 rad mishavad gharar darad");
        }

        else 
        {
            Console.WriteLine("P3 rooye khatty ke az P1 va P2 rad mishavad gharar nadarad");
        }

        Console.ReadKey();
    }

}