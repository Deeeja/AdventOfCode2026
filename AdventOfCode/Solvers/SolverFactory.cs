using AdventOfCode.Solvers.Interface;
using AdventOfCode.Solvers.Implementation;

namespace AdventOfCode.Solvers
{
    internal class SolverFactory
    {
        public static ISolver GetSolver(short input)
        {
            switch (input)
            {
                case 1:
                    return new Day1();
                case 2:
                    return new Day2();
                case 3:
                    return new Day3();
                case 4:
                    return new Day4();
                case 5:
                    return new Day5();
                case 6:
                    return new Day6();
                default:
                    throw new InvalidDataException("Invalid day provided.");
            }

        }
    }
}
