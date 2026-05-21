using System;
using System.Runtime.InteropServices;
namespace MyAssignment5
{
    class Program
    {
        static void Main()
        {
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();
            double number;
            if (double.TryParse(input, out number))
            {
                double result = Math.Sqrt(number);
                Console.WriteLine($"The square root of {number} is {result}");
            }
            else
            {
                Console.WriteLine("This is not a valid number!");
            }


        }
    }
}
    
    
        
        
            
            
            
            
                
            
                   
    
                    

                
            
    
    

