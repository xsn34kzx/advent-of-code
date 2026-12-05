if (args.Length == 1 && File.Exists(args[0]))
{
    string[] lines = File.ReadAllLines(args[0]);

    Console.WriteLine(
        $@"The map contains:
    - {CountAxisAlignedSquares(lines)} axis-aligned squares
    - {CountAllSquares(lines)} squares in total"
    );
}

int CountAxisAlignedSquares(string[] lines)
{
    int totalLength = lines.Length;
    int squareCount = 0;

    for (int i = 0; i < totalLength - 1; i++)
    {
        string topLine = lines[i];
        for (int j = 0; j < totalLength - 1; j++)
        {
            char topLeft = topLine[j];

            if (topLeft == '#')
            {
                int maxLength = Math.Min(totalLength - j, totalLength - i);

                for (int length = 1; length < maxLength; length++)
                {
                    string bottomLine = lines[i + length];

                    char topRight = topLine[j + length];
                    char bottomLeft = bottomLine[j];
                    char bottomRight = bottomLine[j + length];

                    if (topRight == '#' && bottomLeft == '#' && bottomRight == '#')
                    {
                        squareCount++;
                    }
                }
            }
        }
    }

    return squareCount;
}

int CountAllSquares(string[] lines)
{
    int totalLength = lines.Length;
    int squareCount = 0;

    for (int i = 0; i < totalLength - 1; i++)
    {
        string topLine = lines[i];

        for (int j = 0; j < totalLength - 1; j++)
        {
            int maxLength = Math.Min(totalLength - j, totalLength - i);

            for (int length = 1; length < maxLength; length++)
            {
                string bottomLine = lines[i + length];

                for (int offset = 0; offset < length; offset++)
                {
                    char topLeft = topLine[j + offset];
                    char topRight = lines[i + offset][j + length];
                    char bottomLeft = lines[i + length - offset][j];
                    char bottomRight = bottomLine[j + length - offset];

                    if (
                        topLeft == '#'
                        && topRight == '#'
                        && bottomLeft == '#'
                        && bottomRight == '#'
                    )
                    {
                        squareCount++;
                    }
                }
            }
        }
    }

    return squareCount;
}
