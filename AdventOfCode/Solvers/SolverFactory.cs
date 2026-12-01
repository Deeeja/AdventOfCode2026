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
                default:
                    throw new InvalidDataException("Invalid day provided.");
            }

        }
    }
}
