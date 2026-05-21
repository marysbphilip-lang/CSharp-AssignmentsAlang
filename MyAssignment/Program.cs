using System;
namespace MyAssignment4
{
    class Program
    {
        static void Main()
        {
            DateTime dob = new DateTime(1988, 09, 13);
            DateTime today = DateTime.Today;
            int daysOld = (today - dob).Days;
            Console.WriteLine($"You are {daysOld} days old!");
            
        }
    }
}
