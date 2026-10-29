using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");
 


for (int i = 0; i < 4; i++)
{
   
    for (int j = 0; j < 6; j++)
    {
       

        if (i == 0||i==3)
        {
            Console.Write("*");
            if (j == 5)
            {
                Console.WriteLine("");
            }

        }
        else
        {
            if (j == 0 || j == 5)
            {
                Console.Write("*");
            }
            else
            {
                Console.Write(" ");
            }
            if (j == 5)
            {
                Console.WriteLine("");
            }
        }


      

    }


}







