using AdventOfCode.Solvers.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Solvers.Implementation
{
    internal class Day1 : ISolver
    {
        public string SolveP1(string[] input)
        {
            List<long> colInput = ParseInput(input);
            return SolveP1I(colInput).ToString();
        }

        public string SolveP2(string[] input)
        {
            List<long> colInput = ParseInput(input);
            foreach (string p in input)
            {
                colInput.Add(long.Parse(p));
            }
            return SolveP2I(colInput).ToString();
        }

        private List<long> ParseInput(string[] input)
        {
            List<long> colInput = new List<long>();
            foreach (string p in input)
            {
                colInput.Add(long.Parse(p));
            }
            return colInput;
        }

        private long SolveP1I(List<long> input)
        {
            Dictionary<long, int> counts = new Dictionary<long, int>();
            foreach (long l in input)
            {
                if (counts.ContainsKey(l))
                {
                    counts[l]++;
                    continue;
                }
                counts[l] = 1;
            }
            List<KeyValuePair<long, int>> colAnswer = counts.OrderByDescending(c => c.Value).ToList();
            if (colAnswer.Count < 3)
            {
                throw new InvalidDataException("Invalid input.");
                return 0;
            }
            return colAnswer[0].Key * colAnswer[1].Key * colAnswer[2].Key;
        }

        private long SolveP2I(List<long> input)
        {
            Dictionary<long, int> counts = new Dictionary<long, int>();
            foreach (long l in input)
            {
                if (counts.ContainsKey(l))
                {
                    counts[l]++;
                    continue;
                }
                counts[l] = 1;
            }
            List<KeyValuePair<long, int>> colAnswer = counts.OrderBy(c => c.Value).ToList();
            if (colAnswer.Count < 3)
            {
                throw new InvalidDataException("Invalid input.");
                return 0;
            }
            return colAnswer[0].Key * colAnswer[1].Key * colAnswer[2].Key;
        }

    }
}
