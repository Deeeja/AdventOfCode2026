using AdventOfCode.Solvers.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Solvers.Implementation
{
    internal class Day4 : ISolver
    {
        const char WILDCARD = '?';

        public string SolveP1(string[] input)
        {
            return SolveP1I(input);
        }
        public string SolveP2(string[] input)
        {
            return SolveP2I(input);
        }

        private string SolveP1I(string[] input)
        {
            int iTotalInstructions = 0;
            foreach (string szLine in input)
            {
                iTotalInstructions += GetMinimumInstructionsForLine(szLine);
            }
            return iTotalInstructions.ToString();
        }
        private string SolveP2I(string[] input)
        {
            string szTest = string.Join(string.Empty, input);
            return GetMinimumInstructionsForLine(szTest).ToString();
        }

        private int GetMinimumInstructionsForLine(string line)
        {
            int iMinInstructions = 1;
            int iFirstNonWildcard = -1;
            for (int iIndex = 0; iIndex < line.Length; iIndex++)
            {
                if (iFirstNonWildcard < 0)
                {
                    if (line[iIndex] != WILDCARD)
                    {
                        iFirstNonWildcard = iIndex;
                    }
                    else
                    {
                        continue;
                    }
                }
                iMinInstructions = iIndex - iFirstNonWildcard + 1;
                string szTestString = line.Substring(iFirstNonWildcard, iMinInstructions);
                if (CheckTestInstruction(line, szTestString, iFirstNonWildcard)) break;
            }

            return iMinInstructions;
        }

        private bool CheckTestInstruction(string line, string candidate, int startingIndex)
        {
            int iLineLength = line.Length;
            int iTestLength = candidate.Length;
            int iNextTestIndex = startingIndex + iTestLength;
            if (iNextTestIndex >= iLineLength) return true;
            int iLength = Math.Min(iTestLength, iLineLength - iNextTestIndex);
            string szTestString = line.Substring(iNextTestIndex, iLength);
            if (!CompareStrings(szTestString, ref candidate)) return false;
            return CheckTestInstruction(line, candidate, iNextTestIndex);
        }

        private bool CompareStrings(string test, ref string input)
        {
            if (test.Equals(input)) return true;

            for(int iIndex = 0; iIndex < test.Length; iIndex++)
            {
                if (test[iIndex] == WILDCARD) continue;
                if (input[iIndex] == WILDCARD)
                {
                    char[] acInput = input.ToCharArray();
                    acInput[iIndex] = test[iIndex];
                    input = new string(acInput);
                }
                if (test[iIndex] != input[iIndex]) return false;
            }
            return true;
        }
    }
}
