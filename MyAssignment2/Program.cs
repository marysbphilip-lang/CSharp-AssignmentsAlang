using System;
namespace MyAssignment2
{
    class Program
    {
        static void Main()
        {
            const int MaxScore = 100;
            Console.Write("Enter your score: ");
            int score = int.Parse(Console.ReadLine());
            double percentage = (double)score /MaxScore * 100;
            Console.WriteLine($"You scored {percentage}% out of {MaxScore}");
            

        }
    }
}