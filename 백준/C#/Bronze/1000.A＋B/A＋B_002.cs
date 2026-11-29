using System;
using System.Linq;

class PS
{
    static void Main()
    {
        int sum = (Console.ReadLine() ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .Sum();

        Console.WriteLine(sum);
    }
}