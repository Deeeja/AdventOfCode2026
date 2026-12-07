using AdventOfCode.Solvers.Interface;
using System;
using System.Collections;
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
            Grid oGrid = ParseInput(input);
            int iGridWidth = (int)Math.Sqrt(oGrid.Center.Count + oGrid.Edges.Count + oGrid.Corners.Count);
            List<int> colCenterEdges = GetCenterEdgePieces(oGrid, iGridWidth);
            int iCenterLight = GetCenterLight(oGrid, iGridWidth, colCenterEdges);
            return iCenterLight.ToString();
        }
        private string SolveP2I(string[] input)
        {
            return string.Empty;
        }

        private Grid ParseInput(string[] input)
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
            Grid oGrid = new();
            foreach (KeyValuePair<int,List<int>> oLight in colLights)
            {
                if (oLight.Value.Count == 2)
                    oGrid.Corners.Add(oLight.Key, oLight.Value);
                else if (oLight.Value.Count == 3)
                    oGrid.Edges.Add(oLight.Key, oLight.Value);
                else if (oLight.Value.Count == 4)
                    oGrid.Center.Add(oLight.Key, oLight.Value);
                else
                    throw new InvalidDataException($"A light [{oLight.Key}] contained an invalid number of connections: {oLight.Value.Count}.");
            }
            return oGrid;
        }

        private List<int> GetCenterEdgePieces(Grid oGrid, int gridWidth)
        {
            List<int> colCenterEdges = new(4);
            int iDistanceFromCorner = gridWidth / 2;
            foreach(KeyValuePair<int, List<int>> oCorner in oGrid.Corners)
            {
                foreach(int iLight in oCorner.Value)
                {
                    StepThroughGrid(oGrid.Edges, iLight, [oCorner.Key], iDistanceFromCorner, colCenterEdges);
                }
            }
            return colCenterEdges;
        }

        private int GetCenterLight(Grid grid, int gridWidth, List<int> centerEdgeLights)
        {
            if (centerEdgeLights.Count != 4) throw new InvalidDataException("Grid does not contain 4 center edge pieces.");
            List<int> colCandidates = new();
            int iDistanceFromEdge = gridWidth / 2;
            foreach (int iEdgePiece in centerEdgeLights)
            {
                foreach (int iLight in grid.Edges[iEdgePiece])
                {
                    List<int> colCurrentLights = new();
                    StepThroughGrid(grid.Center, iLight, [iEdgePiece], iDistanceFromEdge, colCurrentLights);
                    if (colCurrentLights.Count == 0) continue;
                    if (colCandidates.Count == 0)
                    {
                        colCandidates = colCurrentLights;
                    }
                    else
                    {
                        colCandidates = colCandidates.Intersect(colCurrentLights).ToList();
                    }
                }
            }
            if (colCandidates.Count != 1) throw new InvalidOperationException("Unable to find center light.");
            return colCandidates[0];
        }

        private void StepThroughGrid(Dictionary<int, List<int>> set, int light, List<int> currentSteps, int totalSteps, List<int> lightsXAway)
        {
            if (!set.ContainsKey(light)) return;
            currentSteps.Add(light);
            if (currentSteps.Count == totalSteps +1)
            {
                if(!lightsXAway.Contains(light)) lightsXAway.Add(light);
                return;
            }
            foreach(int iPotentialLight in set[light])
            {
                if (!currentSteps.Contains(iPotentialLight))
                {
                    StepThroughGrid(set, iPotentialLight, [.. currentSteps], totalSteps, lightsXAway);
                }
            }
        }

        private class Grid
        {
            public Dictionary<int, List<int>> Corners = [];
            public Dictionary<int, List<int>> Edges = [];
            public Dictionary<int, List<int>> Center = [];

        }
    }
}
