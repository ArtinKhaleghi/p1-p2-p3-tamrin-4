using System;

class program 
{ 
static void Main()
    {

        Console.WriteLine("lotfan 2 adad vared konid");
        
        Console.WriteLine("tavajoh konid ke barname adad ashari ra tabdil be adad sahih mikonad");
        
        Console.WriteLine("n = ");
        
        double n =Convert.ToDouble( Console.ReadLine());
        
        n = Convert.ToInt32(n);
        
        Console.WriteLine("m = ");
        
        double m =Convert.ToDouble( Console.ReadLine()); 
        
        m = Convert.ToInt32(m);

        Console.WriteLine("\n halat ha ra entekhab konid :");
     
        Console.WriteLine("1) namayesh aadad zooj");
        
        Console.WriteLine("2) namayesh aadad fard");
        
        Console.WriteLine("3) namayesh adad aval");
        
        Console.WriteLine("4) namyesh ayinei boodan");
        
        Console.WriteLine("5) namayesh adad kamel boodan");
        
        int choice = Console.ReadLine("gozine khod ra vared konid (1-5): ", 1, 5);




    }

}