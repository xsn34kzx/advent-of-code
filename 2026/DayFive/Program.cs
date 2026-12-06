if (args.Length == 1 && File.Exists(args[0]))
{
    string[] buttons = File.ReadAllText(args[0]).Trim().Split(" ");

    Console.WriteLine(
        $@"The sum of all distinct numbers:
    - Using three button presses, {CalculateSumThreePresses(buttons)}
    - Using any number of button presses, {CalculateSumFourDigits(buttons)}"
    );
}

int CalculateSumFourDigits(string[] buttons)
{
    HashSet<int> previousResults = [0];
    HashSet<int> allResults = [];
    int sum = 0;

    while (previousResults.Count != 0)
    {
        HashSet<int> newResults = [];

        foreach (int result in previousResults)
        {
            foreach (string button in buttons)
            {
                int newResult = ProcessButton(button, result);
                if (newResult < 10000 && !allResults.Contains(newResult))
                {
                    newResults.Add(newResult);
                    allResults.Add(newResult);
                }
            }
        }

        previousResults = newResults;
    }

    foreach (int number in allResults)
    {
        sum += number;
    }

    return sum;
}

int CalculateSumThreePresses(string[] buttons)
{
    HashSet<int> previousResults = [0];
    int sum = 0;

    for (int i = 0; i < 3; i++)
    {
        HashSet<int> newResults = [];

        foreach (int result in previousResults)
        {
            foreach (string button in buttons)
            {
                newResults.Add(ProcessButton(button, result));
            }
        }

        previousResults = newResults;
    }

    foreach (int number in previousResults)
    {
        sum += number;
    }

    return sum;
}

int ProcessButton(string button, int input)
{
    string operation = button[1..^1];

    switch (operation[0])
    {
        case '*':
            int multiplicand = operation[1] - '0';
            return input * multiplicand;
        case '/':
            if (input == 0)
            {
                return 0;
            }

            int divisor = operation[1] - '0';
            return input / divisor;
        case 'o':
            int result = 0;
            int placeValue = 1;
            int dividend = input;

            while (dividend != 0)
            {
                result += dividend % 8 * placeValue;
                dividend /= 8;
                placeValue *= 10;
            }

            return result;
        case 'b':
            if (input == 0)
            {
                return 0;
            }

            return input / 10;
        default:
            if (operation.Length == 1)
            {
                int value = operation[0] - '0';
                if (input == 0)
                {
                    return value;
                }

                return input * 10 + value;
            }
            else if (operation.Length == 4)
            {
                int src = operation[0] - '0';
                int dst = operation[3] - '0';
                int currPlaceValue = 1;
                int value = 0;

                if (input != 0)
                {
                    do
                    {
                        int digit = input % 10;

                        if (digit == src)
                        {
                            digit = dst;
                        }

                        value += digit * currPlaceValue;
                        currPlaceValue *= 10;
                        input /= 10;
                    } while (input != 0);
                }
                else if (src == 0)
                {
                    value = dst;
                }

                return value;
            }

            return 0;
    }
}
