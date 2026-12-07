using AdventOfCode.Solvers.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Solvers.Implementation
{
    internal class Day6 : ISolver
    {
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
            Dictionary<int, List<int>> colLights = ParseInput(input);
            return string.Empty;
        }
        private string SolveP2I(string[] input)
        {
            return string.Empty;
        }

        private Dictionary<int, List<int>> ParseInput(string[] input)
        {
            Dictionary<int, List<int>> colLights = new(input.Length);
            foreach (string szLine in input)
            {
                string[] aszInstructions = szLine.Split("-", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (aszInstructions.Length != 2) throw new InvalidDataException($"Invalid instruction provided: {szLine}");
                int iLight = Convert.ToInt32(aszInstructions[0]);
                List<int> colConnectedLights = aszInstructions[1].Split(",", StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
                if (!colLights.ContainsKey(iLight))
                {
                    colLights.Add(iLight, colConnectedLights);
                }
                else
                {
                    foreach (int iConnectedLight in colConnectedLights)
                    {
                        if (colLights[iLight].Contains(iConnectedLight)) continue;
                        colLights[iLight].Add(iConnectedLight);
                    }
                }
                foreach (int iConnectedLight in colConnectedLights)
                {
                    if (!colLights.ContainsKey(iConnectedLight))
                    {
                        colLights.Add(iConnectedLight, new() { iLight });
                    }
                    else
                    {
                        if (colLights[iConnectedLight].Contains(iLight)) continue;
                        colLights[iConnectedLight].Add(iLight);
                    }
                }
            }
            return colLights;
        }
    }
}
