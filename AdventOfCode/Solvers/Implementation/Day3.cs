using AdventOfCode.Solvers.Interface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Solvers.Implementation
{
    internal class Day3 : ISolver
    {
        const char TREE = '#';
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
            char[,] acGrid = ParseInput(input);
            return CountTotalSquares(acGrid, false).ToString();
        }
        private string SolveP2I(string[] input)
        {
            char[,] acGrid = ParseInput(input);
            return CountTotalSquares(acGrid, true).ToString();
        }

        private char[,] ParseInput(string[] input)
        {
            int iRows = input.Length;
            int iCols = input[0].Length;
            char[,] acGrid = new char[iRows, iCols];
            for (int iRow = 0; iRow < iRows; iRow++)
            {
                if (input[iRow].Length != iCols)
                    throw new InvalidDataException("Invalid input.");
                for (int iCol = 0; iCol < iCols; iCol++)
                {
                    acGrid[iRow, iCol] = input[iRow][iCol];
                }
            }
            return acGrid;
        }

        private int CountTotalSquares(char[,] grid, bool countRotational)
        {
            int iRowCount = grid.GetLength(0);
            int iColCount = grid.GetLength(1);
            int iCount = 0;
            // count - 1 because this solve only cares about top left corner of squares, which bottom row and rightmost column cannot be
            for (int iRow = 0; iRow < iRowCount - 1; iRow++)
            {
                for (int iCol = 0; iCol < iColCount - 1; iCol++)
                {
                    iCount += CountSquaresForSingleCorner(grid, iRowCount, iColCount, iRow, iCol, countRotational);
                }
            }
            return iCount;
        }

        private int CountSquaresForSingleCorner(char[,] grid, int rowCount, int colCount, int rowIndex, int colIndex, bool countRotational)
        {
            if (grid[rowIndex, colIndex] != TREE) return 0;
            int iRowsLeft = rowCount - rowIndex - 1;
            int iColsLeft = colCount - colIndex - 1;
            int iMaxSquareSize = Math.Min(iRowsLeft, iColsLeft);
            int iSquareCount = 0;
            for (int iRow = rowIndex + 1; iRow <= rowIndex + iMaxSquareSize; iRow++)
            {
                int iTreeSize = iRow - rowIndex;
                if (grid[iRow, colIndex] == TREE && grid[iRow, colIndex + iTreeSize] == TREE && grid[rowIndex, colIndex + iTreeSize] == TREE)
                {
                    iSquareCount++;
                }
                if (countRotational)
                    iSquareCount += CountRotationalSquares(grid, rowCount, colCount, rowIndex, colIndex, iRow - rowIndex);
            }
            return iSquareCount;
        }

        private int CountRotationalSquares(char[,] grid, int rowCount, int colCount, int startingRow, int startingCol, int rowsTraveled)
        {
            int iCount = 0;
            for (int iCol = startingCol + 1; iCol < colCount; iCol++)
            {
                // bottom left corner
                if (grid[startingRow + rowsTraveled, iCol] != TREE) continue;
                int iColsTraveled = iCol - startingCol;
                if (startingRow - iColsTraveled < 0 ||
                    startingRow + rowsTraveled - iColsTraveled < 0 ||
                    startingCol + rowsTraveled >= colCount ||
                    startingCol + iColsTraveled + rowsTraveled >= colCount)
                    break;

                // top right corner
                if (grid[startingRow - iColsTraveled, startingCol + rowsTraveled] != TREE) continue;

                // bottom left corner
                if (grid[startingRow + rowsTraveled - iColsTraveled, startingCol + iColsTraveled + rowsTraveled] != TREE) continue;
                iCount++;

            }
            return iCount;
        }
    }
}
