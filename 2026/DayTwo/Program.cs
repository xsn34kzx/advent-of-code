if (args.Length == 1 && File.Exists(args[0]))
{
    StreamReader streamReader = new(args[0]);
    Dictionary<char, int> distances = new()
    {
        { 'r', 0 },
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 },
    };

    string? line = streamReader.ReadLine();

    if (line != null)
    {
        Console.WriteLine($"Distance traveled by robot: {CalculateTotalDistance(distances, line)}");
        Console.WriteLine(
            $"Distance that could be traveled by robot: {CalculateMaximumDistance(distances, line)}"
        );
    }
}

int CalculateTotalDistance(Dictionary<char, int> distances, string line)
{
    int totalDistance = 0;
    char lastWaypoint = 'r';

    foreach (char waypoint in line)
    {
        int distance = distances[waypoint] - distances[lastWaypoint];
        if (distance <= 0)
        {
            distance += 6;
        }
        totalDistance += distance;

        lastWaypoint = waypoint;
    }

    return totalDistance;
}

int CalculateMaximumDistance(Dictionary<char, int> distances, string line)
{
    Dictionary<char, int> waypointFrequency = [];
    int totalDistance = 0;
    char lastWaypoint = 'r';

    foreach (char waypoint in line)
    {
        if (waypointFrequency.TryGetValue(waypoint, out int count))
        {
            waypointFrequency[waypoint] = count + 1;
        }
        else
        {
            waypointFrequency[waypoint] = 1;
        }
    }

    for (int i = 0; i < line.Length; i++)
    {
        int maxDistance = int.MinValue;
        int extra = default;
        char maxWaypoint = default;

        foreach (var pair in waypointFrequency)
        {
            int distance = distances[pair.Key] - distances[lastWaypoint];
            if (distance <= 0)
            {
                distance += 6;
            }

            if (distance > maxDistance)
            {
                maxDistance = distance;
                extra = pair.Value - 1;
                maxWaypoint = pair.Key;
            }
        }

        totalDistance += maxDistance + 6 * extra;
        i += extra;

        lastWaypoint = maxWaypoint;
        waypointFrequency.Remove(lastWaypoint);
    }

    return totalDistance;
}
