namespace AdventOfCode;

public static class Day5
{
    public static void Solve()
    {
        Console.WriteLine("Part 1: " + Microwave("Input/input7.txt"));
        Console.WriteLine("Part 2: " + MicrowaveUnlimited("Input/input7.txt"));
    }

    private static int Microwave(string filepath)
    {
        var buttons = string.Concat(File.ReadAllLines(filepath)).Split(' ');
        var numbers = new HashSet<int>();

        foreach (var button in buttons)
        {
            numbers.Add(Calculate(0, button));
        }

        foreach (var buttonx in buttons)
        {
            foreach (var buttony in buttons)
            {
                var value1 = Calculate(0, buttonx);
                numbers.Add(Calculate(value1, buttony));
            }
        }

        foreach (var buttonX in buttons)
        {
            foreach (var buttonY in buttons)
            {
                foreach (var buttonZ in buttons)
                {
                    var value1 = Calculate(0, buttonX);
                    var value2 = Calculate(value1, buttonY);
                    numbers.Add(Calculate(value2, buttonZ));
                }
            }
        }

        return numbers.Sum();
    }

    private static int MicrowaveUnlimited(string filepath)
    {
        var buttons = File.ReadAllText(filepath)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        var numbers = new HashSet<int> { 0 };
        var value = 0;
        IterateButtons(buttons, value, numbers);
        return numbers.Sum();
    }

    private static void IterateButtons(string[] buttons, int value, HashSet<int> numbers)
    {
        numbers.Add(value);
        foreach (var button in buttons)
        {
            var v = Calculate(value, button);
            if (v > 9999)
                continue;
            if (numbers.Contains(v))
                continue;
            IterateButtons(buttons, v, numbers);
        }
    }

    private static int Calculate(int value, string button)
    {
        if (button is ['[', _, ']'])
        {
            return int.Parse(value == 0 ? button[1].ToString() : string.Concat(value.ToString(), button[1].ToString()));
        }

        if (button is ['[', '*', _, ']'])
        {
            return value * int.Parse(button[2].ToString());
        }

        if (button is ['[', '/', _, ']'])
        {
            return value / int.Parse(button[2].ToString());
        }

        if (button.Equals("[oct]"))
        {
            return Convert.ToInt32(Convert.ToString(value, 8));
        }

        if (button.Equals("[bksp]"))
        {
            var resultString = value.ToString();
            return value != 0 ? int.Parse(resultString.Length > 1 ? resultString[..^1] : resultString) : value;
        }

        if (button is ['[', _, '-', '>', _, ']'])
        {
            return value == 0 ? int.Parse(button[4].ToString()) : int.Parse(value.ToString().Replace(button[1], button[4]));
        }

        return 0;
    }
}