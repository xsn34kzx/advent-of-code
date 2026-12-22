if (args.Length == 1 && File.Exists(args[0]))
{
    Console.WriteLine($"Location ID produced by item number 2026: {CalculateLocationId(2026)}");
    Console.WriteLine(
        $"Amount of Location IDs that produce item number 2026: {FindLocationIds(2026)}"
    );
}

long FindLocationIds(long itemNumber)
{
    string[] instructions = File.ReadAllLines(args[0]);
    Stack<(long, long)> previousRanges = new();
    List<(long, long)> nextRanges = [];
    long amount = 0;

    previousRanges.Push((itemNumber, itemNumber));

    for (int i = instructions.Length - 1; i >= 0; --i)
    {
        string[] tokens = instructions[i].Split(" ");

        while (previousRanges.Count > 0)
        {
            var result = previousRanges.Pop();
            var acc = SolveForAcc(tokens[2], tokens[4], result, tokens[3][0]);

            if (tokens.Length == 9)
            {
                long valueCondition = long.Parse(tokens[8]);

                switch (tokens[7][0])
                {
                    case '<':
                        acc.Item2 = Math.Min(acc.Item2, valueCondition - 1);
                        result.Item1 = Math.Max(result.Item1, valueCondition);
                        break;
                    case '>':
                        acc.Item1 = Math.Max(acc.Item1, valueCondition + 1);
                        result.Item2 = Math.Min(result.Item2, valueCondition);
                        break;
                    default:
                        Console.WriteLine("Unknown conditional detected!");
                        break;
                }

                if (acc.Item1 <= acc.Item2)
                {
                    nextRanges.Add(acc);
                }

                if (result.Item1 <= result.Item2)
                {
                    nextRanges.Add(result);
                }
            }
            else
            {
                nextRanges.Add(acc);
            }
        }

        nextRanges.Sort();

        for (int j = 0; j < nextRanges.Count; j++)
        {
            var currentRange = nextRanges[j];
            if (previousRanges.Count > 0 && previousRanges.Peek().Item2 >= currentRange.Item1 - 1)
            {
                currentRange.Item1 = previousRanges.Pop().Item1;
            }
            previousRanges.Push(currentRange);
        }

        nextRanges.Clear();
    }

    while (previousRanges.Count != 0)
    {
        var range = previousRanges.Pop();
        amount += Math.Abs(range.Item2 - range.Item1) + 1;
    }

    return amount;
}

long CalculateLocationId(long itemNumber)
{
    foreach (string instruction in File.ReadLines(args[0]))
    {
        string[] tokens = instruction.Split(" ");

        if (tokens.Length == 9)
        {
            if (ProcessConditional(tokens[8], itemNumber, tokens[7][0]))
            {
                itemNumber = ProcessOperation(tokens[2], tokens[4], itemNumber, tokens[3][0]);
            }
        }
        else
        {
            itemNumber = ProcessOperation(tokens[2], tokens[4], itemNumber, tokens[3][0]);
        }
    }

    return itemNumber;
}

long ProcessOperation(string operandOne, string operandTwo, long acc, char op)
{
    long valueOne = default;
    long valueTwo = default;

    if (operandOne[0] == 'a')
    {
        valueOne = acc;
    }
    else
    {
        valueOne = long.Parse(operandOne);
    }

    if (operandTwo[0] == 'a')
    {
        valueTwo = acc;
    }
    else
    {
        valueTwo = long.Parse(operandTwo);
    }

    switch (op)
    {
        case '+':
            return valueOne + valueTwo;
        case '-':
            return valueOne - valueTwo;
        default:
            Console.WriteLine("Unknown operation detected!");
            return 0;
    }
}

bool ProcessConditional(string operandTwo, long acc, char cond)
{
    long valueOne = acc;
    long valueTwo = long.Parse(operandTwo);

    switch (cond)
    {
        case '<':
            return valueOne < valueTwo;
        case '>':
            return valueOne > valueTwo;
        default:
            Console.WriteLine("Unknown conditional detected!");
            return false;
    }
}

(long, long) SolveForAcc(string operandOne, string operandTwo, (long, long) result, char op)
{
    if (operandOne[0] == 'a')
    {
        long valueTwo = long.Parse(operandTwo);
        switch (op)
        {
            case '+':
                return (result.Item1 - valueTwo, result.Item2 - valueTwo);
            case '-':
                return (result.Item1 + valueTwo, result.Item2 + valueTwo);
            default:
                Console.WriteLine("Unknown operator detected!");
                return (0, 0);
        }
    }
    else if (operandTwo[0] == 'a')
    {
        long valueOne = long.Parse(operandOne);
        switch (op)
        {
            case '+':
                return (result.Item1 - valueOne, result.Item2 - valueOne);
            case '-':
                return (valueOne - result.Item2, valueOne - result.Item1);
            default:
                Console.WriteLine("Unknown operator detected!");
                return (0, 0);
        }
    }

    Console.WriteLine("\"acc\" variable not detected!");
    return (0, 0);
}
