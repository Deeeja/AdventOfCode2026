using AdventOfCode.Solvers.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Solvers.Implementation
{
    internal class Day2 : ISolver
    {
        public string SolveP1(string[] input)
        {
            if (input.Count() != 1)
                throw new InvalidDataException("Invalid input.");
            return SolveP1I(input[0]);
        }
        public string SolveP2(string[] input)
        {
            if (input.Count() != 1)
                throw new InvalidDataException("Invalid input.");
            return SolveP2I(input[0]);
        }

        private string SolveP1I(string input)
        {
            short[] asPositions = ConvertInstructions(input);
            return CalculateSteps(asPositions).ToString();

        }

        private string SolveP2I(string input)
        {
            short[] asPositions = ConvertInstructions(input);
            Array.Sort(asPositions);
            Array.Reverse(asPositions);
            return CalculateSteps(asPositions).ToString();
        }

        /// <summary>
        /// Calculates number of steps to complete instructions
        /// </summary>
        private int CalculateSteps(short[] positions)
        {
            short sPos = 0;
            int iSteps = 0;
            foreach (short sPosition in positions)
            {
                short sWaypointValue = sPosition;
                short sNewPos = sPosition;
                if (sPos >= sWaypointValue)
                {
                    sWaypointValue += 6;
                }
                iSteps += (sWaypointValue - sPos);
                sPos = sNewPos;
            }
            return iSteps;
        }

        /// <summary>
        /// Converts input instructions into array of positions
        /// </summary>
        private short[] ConvertInstructions(string input)
        {
            input = input.ToLower().Trim();
            short[] asPositions = new short[input.Length];
            int iIndex = 0;
            foreach (char cWaypoint in input)
            {
                asPositions[iIndex] = ConvertLetter(cWaypoint);
                iIndex++;
            }
            return asPositions;
        }

        /// <summary>
        /// Converts letter to corresponding position relative to starting point 0
        /// </summary>
        private short ConvertLetter(char letter)
        {
            switch (letter)
            {
                case 'r':
                    return 6;
                case 'o':
                    return 1;
                case 'y':
                    return 2;
                case 'g':
                    return 3;
                case 'b':
                    return 4;
                case 'v':
                    return 5;
                default:
                    throw new InvalidDataException("Invalid letter.");
            }
        }
    }
}
