namespace AdventCode2027.Models;

public class ElfMicrowave
{
    public Dictionary<int, string> Buttons { get; set; } = new Dictionary<int, string>();
    public Dictionary<int, int> Combos { get; set; } = new Dictionary<int, int>();

    public ElfMicrowave(string inButtons)
    {
        Buttons = inButtons.Split(new char[] { ' ', '[', ']' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select((button, index) => new { Button = button, Index = index })
                            .ToDictionary(x => x.Index, x => x.Button);
    }

    public int PressButton(int button, int inDisplay)
    {
        if (!Buttons.ContainsKey(button))
            throw new ArgumentException($"Button '{button}' does not exist on this microwave.");

        var btnText = Buttons[button];
        int output = 0;
        switch (btnText[0])
        {
            case 'b':
                // Handle backspace logic
                output = inDisplay / 10; // Example: remove last digit
                break;
            case 'o':
                int octalValue = Convert.ToInt32(Convert.ToString(inDisplay, 8));
                output = octalValue;
                break;
            case '*':
                // multiply
                output = inDisplay * Convert.ToInt32(btnText[1].ToString());
                break;
            case '/':
                // divide
                output = inDisplay / Convert.ToInt32(btnText[1].ToString());
                break;
            default:
                if (btnText.Length == 1 && char.IsDigit(btnText[0]))
                {
                    // Handle digit button press
                    output = inDisplay * 10 + (btnText[0] - '0');
                }
                else if (btnText.Contains("->"))
                {
                    // Handle range button press
                    var parts = btnText.Split("->", StringSplitOptions.RemoveEmptyEntries);
                    var temp = inDisplay.ToString();
                    temp = temp.Replace(parts[0], parts[1]);
                    output = int.Parse(temp);
                }
                else
                {
                    throw new ArgumentException($"Button '{btnText}' is not recognized.");
                }
                break;
        }
        if (output > 9999)
        {
            output = inDisplay;
        }
        return output;
    }

    public int ListOf1to3ClickCombinations()
    {
        Combos.Clear();

        for (int i = 0; i < Buttons.Count; i++)
        {
            int firstClick = PressButton(i, 0);
            AddCombination(firstClick);
            for (int j = 0; j < Buttons.Count; j++)
            {
                int secondClick = PressButton(j, firstClick);
                AddCombination(secondClick);
                for (int k = 0; k < Buttons.Count; k++)
                {
                    int thirdClick = PressButton(k, secondClick);
                    AddCombination(thirdClick);
                }
            }
        }
        int total = Combos.Keys.Sum();
        return total;
    }

    public int ListOfCombinationsUpto4Digits()
    {
        Combos.Clear();

        // Seed the first level of single button presses
        for (int i = 0; i < Buttons.Count; i++)
        {
            int firstClick = PressButton(i, 0);
            AddCombination(firstClick);
        }

        int comboCount = Combos.Count;
        do
        {
            comboCount = Combos.Count;
            var startClicks = Combos.Keys.ToList();
            foreach (var startClick in startClicks)
            {
                for (int i = 0; i < Buttons.Count; i++)
                {
                    int thisClick = PressButton(i, startClick);
                    AddCombination(thisClick);
                }
            }
        } while (comboCount < Combos.Count);

        int total = Combos.Keys.Sum();
        return total;
    }

    public void AddCombination(int value)
    {
        if (Combos.ContainsKey(value))
        {
            Combos[value]++;
        }
        else
        {
            Combos[value] = 1;
        }
    }
}
