using AdventOfCode.Solvers;
using AdventOfCode.Solvers.Interface;
using System.Diagnostics;

internal class Program
{
    static void Main(string[] args)
    {
        ISolver oSolver;
        Console.WriteLine("Which day is it?");
        string? szUserAnswer = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(szUserAnswer) || !short.TryParse(szUserAnswer, out short sDay))
        {
            Console.WriteLine("Invalid Input.");
            return;
        }
        try
        {
            oSolver = SolverFactory.GetSolver(sDay);
        }
        catch (InvalidDataException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        Console.WriteLine("Part 1 or 2? (1/2)");
        szUserAnswer = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(szUserAnswer) || !short.TryParse(szUserAnswer, out short sPart) || (sPart != 1 && sPart != 2))
        {
            Console.WriteLine("Invalid Input.");
            return;
        }

        string szPath = Path.Combine(AppContext.BaseDirectory, "Input", $"Day{sDay}.txt");
        string[] aszText = File.ReadAllLines(szPath)
                            .Select(line => line.Trim())
                            .ToArray();
        string szAnswer;
        long lStartTime;
        TimeSpan oElapsed;
        try
        {
            if (sPart == 1)
            {
                lStartTime = Stopwatch.GetTimestamp();
                szAnswer = oSolver.SolveP1(aszText);
                oElapsed = Stopwatch.GetElapsedTime(lStartTime);
            }
            else
            {
                lStartTime = Stopwatch.GetTimestamp();
                szAnswer = oSolver.SolveP2(aszText);
                oElapsed = Stopwatch.GetElapsedTime(lStartTime);
            }
            Console.WriteLine("Answer: " + szAnswer);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
        
        Console.WriteLine($"Execution time: {oElapsed.TotalMilliseconds} ms");
    }
}