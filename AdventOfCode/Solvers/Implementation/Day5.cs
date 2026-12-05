using AdventOfCode.Solvers.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Solvers.Implementation
{
    internal class Day5 : ISolver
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
            List<Button> colButtons = ParseButtons(input);
            List<int> colPossibleValues = new();
            foreach (Button oFirstButton in colButtons)
            {
                int iMicrowaveText = 0;
                int iFirstButtonValue = InputButton(oFirstButton, iMicrowaveText);

                for (int iSecondButtonIndex = -1; iSecondButtonIndex < colButtons.Count; iSecondButtonIndex++)
                {
                    iMicrowaveText = iFirstButtonValue;
                    if (iSecondButtonIndex < 0)
                    {
                        colPossibleValues.Add(iMicrowaveText);
                        continue;
                    }
                    int iSecondButtonValue = InputButton(colButtons[iSecondButtonIndex], iMicrowaveText);
                    for (int iThirdButtonIndex = -1; iThirdButtonIndex < colButtons.Count; iThirdButtonIndex++)
                    {
                        iMicrowaveText = iSecondButtonValue;
                        if (iThirdButtonIndex < 0)
                        {
                            colPossibleValues.Add(iMicrowaveText);
                            continue;
                        }
                        int iThirdButtonValue = InputButton(colButtons[iThirdButtonIndex], iMicrowaveText);
                        colPossibleValues.Add(iThirdButtonValue);
                    }
                }
            }
            return colPossibleValues.Distinct().Sum().ToString();
        }

        private string SolveP2I(string[] input)
        {
            List<Button> colButtons = ParseButtons(input);
            List<int> colPossibleValues = new();
            foreach (Button oButton in colButtons)
            {
                GetAllPossibleValues(oButton, 0, colButtons, colPossibleValues);
            }
            return colPossibleValues.Distinct().Sum().ToString();
        }

        private void GetAllPossibleValues(Button pressedButton, int microwaveText, List<Button> buttons, List<int> possibleValues)
        {
            int iResult = InputButton(pressedButton, microwaveText);

            if (iResult <= 9999)
            {
                microwaveText = iResult;
            }

            if (possibleValues.Contains(microwaveText)) return;

            possibleValues.Add(microwaveText);

            foreach (Button oButton in buttons)
            {
                GetAllPossibleValues(oButton, microwaveText, buttons, possibleValues);
            }
        }

        private List<Button> ParseButtons(string[] input)
        {
            List<Button> colButtons = new();
            foreach (string szLine in input)
            {
                string[] aszButtons = szLine.Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (string szButton in aszButtons)
                {
                    string szParsedButton = szButton.Replace("[", string.Empty).Replace("]", string.Empty);
                    colButtons.Add(new()
                    {
                        ButtonType = ParseButton(szParsedButton, out int iInput1, out int iInput2),
                        Input = iInput1,
                        Input2 = iInput2
                    });
                }
            }
            return colButtons;
        }

        private ButtonType ParseButton(string buttonText, out int input1, out int input2)
        {
            if (string.IsNullOrWhiteSpace(buttonText)) throw new InvalidDataException("Button text cannot be empty.");

            input1 = 0;
            input2 = 0;

            switch (buttonText.ToLower())
            {
                case "oct":
                    return ButtonType.Octal;
                case "bksp":
                    return ButtonType.Backspace;
            }
            switch (buttonText[0])
            {
                case '*':
                    input1 = Convert.ToInt32(buttonText.Substring(1));
                    return ButtonType.Multiply;
                case '/':
                    input1 = Convert.ToInt32(buttonText.Substring(1));
                    return ButtonType.Divide;
            }
            if (buttonText.IndexOf("->") >= 0)
            {
                string[] aszReplace = buttonText.Split("->", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (aszReplace.Length != 2)
                {
                    throw new InvalidDataException("Invalid replace button format.");
                }
                input1 = Convert.ToInt32(aszReplace[0]);
                input2 = Convert.ToInt32(aszReplace[1]);
                return ButtonType.Replace;
            }
            input1 = Convert.ToInt32(buttonText);
            return ButtonType.Append;
        }


        private int InputButton(Button button, int microwaveTime)
        {
            string szMicrowaveTime = microwaveTime.ToString();
            switch (button.ButtonType)
            {
                case ButtonType.Append:
                    if (microwaveTime > 0)
                    {
                        microwaveTime = Convert.ToInt32(microwaveTime.ToString() + button.Input.ToString());
                    }
                    else
                    {
                        microwaveTime = button.Input;
                    }
                    return microwaveTime;
                case ButtonType.Multiply:
                    microwaveTime *= button.Input;
                    return microwaveTime;
                case ButtonType.Divide:
                    microwaveTime /= button.Input;
                    return microwaveTime;
                case ButtonType.Replace:
                    microwaveTime = Convert.ToInt32(szMicrowaveTime.Replace(button.Input.ToString(), button.Input2.ToString()));
                    return microwaveTime;
                case ButtonType.Octal:
                    string szOctal = Convert.ToString(microwaveTime, 8);
                    microwaveTime = Convert.ToInt32(szOctal);
                    return microwaveTime;
                case ButtonType.Backspace:
                    if (szMicrowaveTime.Length > 1)
                    {
                        szMicrowaveTime = szMicrowaveTime.Substring(0, szMicrowaveTime.Length - 1);
                        microwaveTime = Convert.ToInt32(szMicrowaveTime);
                    }
                    else
                    {
                        microwaveTime = 0;
                    }
                    return microwaveTime;
                default:
                    throw new InvalidDataException("Unexpected button type.");
            }
        }

        private enum ButtonType
        {
            Append = 1,
            Multiply = 2,
            Divide = 3,
            Replace = 4,
            Octal = 5,
            Backspace = 6
        }

        private class Button
        {
            public ButtonType ButtonType;
            public int Input;
            public int Input2;
        }

    }
}
