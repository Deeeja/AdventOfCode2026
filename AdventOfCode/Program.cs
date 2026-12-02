using AdventOfCode.Solvers;
using AdventOfCode.Solvers.Interface;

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

        string szPath = Path.Combine(AppContext.BaseDirectory, "Input", $"Day{sDay}", $"input{sPart}.txt");
        string[] aszText = File.ReadAllLines(szPath);
        string szAnswer;
        try
        {
            if (sPart == 1)
                szAnswer = oSolver.SolveP1(aszText);
            else
                szAnswer = oSolver.SolveP2(aszText);
            Console.WriteLine("Answer: " + szAnswer);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
    }
}