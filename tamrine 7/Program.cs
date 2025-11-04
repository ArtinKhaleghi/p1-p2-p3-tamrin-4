using System;
using System.Data;
class program 
{ 
static void Main()
    {
        Console.WriteLine("4 adad vared konid ");
        
        Console.WriteLine("a = ");
        
        double a = Convert.ToDouble(Console.ReadLine());
       
        Console.WriteLine("b = ");
       
        double b = Convert.ToDouble(Console.ReadLine());
        
        Console.WriteLine("c = ");
        
        double c = Convert.ToDouble(Console.ReadLine());
        
        Console.WriteLine("d = ");
        
        double d = Convert.ToDouble(Console.ReadLine());
        
        double ab = (Math.Abs(a - b));

        double ac = (Math.Abs(a - c));

        double ad = (Math.Abs(a - d));

        if (ab < ac && ab < ad)
        {
            Console.WriteLine("(b) az hame be (a) nazdik tar ast");
        }
        else if (ad < ab && ad < ac)
        {
            Console.WriteLine("(d) az hame be (a) nazdik tar ast");
        }
        else if (ac < ab && ac < ad)
        {
            Console.WriteLine("(c) az hame be (a) nazdik tar ast");
        }

        else
        {
            Console.WriteLine("ERROR");
        }
    }


}