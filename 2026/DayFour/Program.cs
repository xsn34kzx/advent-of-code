using System.Text;

if (args.Length == 1 && File.Exists(args[0]))
{
    Console.WriteLine($@"Minimum required instructions:
    - Reading each line as a barcode, {CalculateInstructionsPerLine()}
    - Reading file as one barcode, {CalculateInstructionsOneLine()}");
}

int CalculateInstructionsPerLine()
{
    int requiredInstructions = 0;
    foreach (string barcode in File.ReadLines(args[0]))
    {
        HashSet<char> uniqueColors = [];

        foreach (char color in barcode)
        {
            if (color != '?')
            {
                uniqueColors.Add(color);
            }
        }

        if (uniqueColors.Count > 1)
        {
            int maxLength = barcode.Length;
            for (int length = uniqueColors.Count; length <= maxLength; length++)
            {
                bool matches = true;
                char[] substring = barcode[..length].ToCharArray();

                for (int j = length; j < maxLength; j += length)
                {
                    StringBuilder stringBuilder = new();
                    if (j + length <= maxLength)
                    {
                        stringBuilder.Append(barcode.AsSpan(j, length));
                    }
                    else
                    {
                        stringBuilder.Append(barcode.AsSpan(j));
                    }
                    string nextSubstring = stringBuilder.ToString();
                    int minLength = Math.Min(length, nextSubstring.Length);

                    for (int k = 0; k < minLength; k++)
                    {
                        char color = substring[k];
                        char nextColor = nextSubstring[k];

                        matches = color == '?' || nextColor == '?' || color == nextColor;

                        if (color == '?' && nextColor != '?')
                        {
                            substring[k] = nextColor;
                        }

                        if (!matches)
                        {
                            break;
                        }
                    }

                    if (!matches)
                    {
                        break;
                    }
                }

                if (matches)
                {
                    requiredInstructions += length;
                    break;
                }
            }
        }
        else
        {
            requiredInstructions++;
        }
    }

    return requiredInstructions;
}

int CalculateInstructionsOneLine()
{
    HashSet<char> uniqueColors = [];
    string barcode = File.ReadAllText(args[0]).ReplaceLineEndings(string.Empty);
    int requiredInstructions = 0;

    foreach (char color in barcode)
    {
        if (color != '?')
        {
            uniqueColors.Add(color);
        }
    }

    if (uniqueColors.Count > 1)
    {
        int maxLength = barcode.Length;
        for (int length = uniqueColors.Count; length <= maxLength; length++)
        {
            bool matches = true;
            char[] substring = barcode[..length].ToCharArray();

            for (int j = length; j < maxLength; j += length)
            {
                StringBuilder stringBuilder = new();
                if (j + length <= maxLength)
                {
                    stringBuilder.Append(barcode.AsSpan(j, length));
                }
                else
                {
                    stringBuilder.Append(barcode.AsSpan(j));
                }
                string nextSubstring = stringBuilder.ToString();
                int minLength = Math.Min(length, nextSubstring.Length);

                for (int k = 0; k < minLength; k++)
                {
                    char color = substring[k];
                    char nextColor = nextSubstring[k];

                    matches = color == '?' || nextColor == '?' || color == nextColor;

                    if (color == '?' && nextColor != '?')
                    {
                        substring[k] = nextColor;
                    }

                    if (!matches)
                    {
                        break;
                    }
                }

                if (!matches)
                {
                    break;
                }
            }

            if (matches)
            {
                requiredInstructions += length;
                break;
            }
        }
    }
    else
    {
        requiredInstructions++;
    }

    return requiredInstructions;
}
