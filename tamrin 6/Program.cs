using System;
class program
{
    static void Main() 
    {
        double n=0,sum=0,sumw=0;
        double w=0;

        n = 1;

        while (true )
        {

            Console.WriteLine("adad vorodi ra vared konid");

             n = Convert.ToDouble(Console.ReadLine());
            if ( n == 0 )
            {
                break;
            }

            Console.WriteLine("vazne adad vorodi ra vared konid");

             w = Convert.ToDouble(Console.ReadLine());

            sum += n*w;
            sumw += w;






        }

        Console.WriteLine(sum/sumw);
    }


}