using System.Text;

if (args.Length == 1 && File.Exists(args[0]))
{
    string[] contents = File.ReadAllLines(args[0]);

    string seed = contents[0][6..];
    int start = int.Parse(contents[1][16..]) - 1;
    int length = int.Parse(contents[2][17..]);

    StringBuilder stringBuilder = new();

    stringBuilder.Append(
        @"The generated password:
    - Starting at the 60th character, "
    );

    foreach (char letter in ConstructPasswordUp(seed, start, length))
    {
        stringBuilder.Append(letter);
    }

    stringBuilder.Append(
        @"
    - Starting at the 100000000000060th character, "
    );

    foreach (char letter in ConstructPasswordDown(seed, start + 100000000000000, length))
    {
        stringBuilder.Append(letter);
    }

    stringBuilder.Append('\r');

    Console.WriteLine(stringBuilder.ToString());
}

char[] ConstructPasswordDown(string seed, long start, int length)
{
    char[] password = new char[length];

    for (int i = 0; i < length; i++)
    {
        long index = start + i;
        long j = long.MaxValue;

        while (j >= seed.Length)
        {
            long n = (long)(1 + Math.Sqrt(1 + 8 * (index - seed.Length))) / 2;
            long k = index - seed.Length - n * (n - 1) / 2;

            j = 2 * n - 2 - k;
            index = j;
        }

        password[i] = seed[(int)j];
    }

    return password;
}

char[] ConstructPasswordUp(string seed, int start, int length)
{
    int targetLength = 0;
    int stepCount = 0;
    int minimumLength = start + length;

    for (int n = 1; targetLength < minimumLength; n++)
    {
        targetLength = seed.Length + n * (n + 1) / 2;
        stepCount = n;
    }

    char[] extendedSeed = new char[targetLength];

    for (int i = 0; i < seed.Length; ++i)
    {
        extendedSeed[i] = seed[i];
    }

    for (int n = 0, currentEnd = seed.Length; n < stepCount; n++)
    {
        int appendLength = n + 1;

        for (int i = 0; i < appendLength; ++i)
        {
            extendedSeed[currentEnd++] = extendedSeed[2 * n - i];
        }
    }

    return extendedSeed[start..(start + length)];
}
