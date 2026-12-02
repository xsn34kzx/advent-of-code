if (args.Length == 1 && File.Exists(args[0]))
{
    Dictionary<int, int> dictionary = [];
    PriorityQueue<int, int> queueLeast = new();
    PriorityQueue<int, int> queueMost = new();
    StreamReader streamReader = new(args[0]);
    string? line = streamReader.ReadLine();

    while (line != null)
    {
        try
        {
            var id = int.Parse(line);
            if (dictionary.TryGetValue(id, out int count))
            {
                dictionary[id] = count + 1;
            }
            else
            {
                dictionary[id] = 1;
            }
        }
        catch
        {
            Console.WriteLine($"\"{line}\" could not be parsed as an integer; skipping it!");
        }

        line = streamReader.ReadLine();
    }

    foreach (var pair in dictionary)
    {
        queueLeast.Enqueue(pair.Key, pair.Value);
        queueMost.Enqueue(pair.Key, -pair.Value);
    }

    int answerMost = 1;
    int answerLeast = 1;
    for (int i = 0; i < 3; i++)
    {
        answerMost *= queueMost.Dequeue();
        answerLeast *= queueLeast.Dequeue();
    }

    Console.WriteLine(
        $"Multiplying the 3 IDs that:\n - Appear the most, {answerMost}\n - Appear the least, {answerLeast}"
    );
}
