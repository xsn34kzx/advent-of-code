if (args.Length == 1 && File.Exists(args[0]))
{
    string[] lines = File.ReadAllLines(args[0]);

    Console.WriteLine(
        $@"The summuations of the instructions needed by each robot in each section multiplied by one another:
    - Moving independent of one another, {CalculateSectorSumsMultiplied(lines)}
    - Moving in broadcast mode, {CalculateSectorSumsMultipliedBroadcast(lines)}"
    );
}

int CalculateManhattanDistance((int, int) src, (int, int) dst)
{
    return Math.Abs(src.Item1 - dst.Item1) + Math.Abs(src.Item2 - dst.Item2);
}

long CalculateInstructionCount(string[] maze, (int, int) src, (int, int) dst)
{
    Dictionary<(int, int), long> distances = [];
    PriorityQueue<(int, int), long> positionDistances = new();
    (int, int)[] directions = [new(-1, 0), new(1, 0), new(0, -1), new(0, 1)];

    distances[src] = 0;
    positionDistances.Enqueue(src, 0);

    while (positionDistances.Count != 0)
    {
        if (distances.ContainsKey(dst))
        {
            break;
        }

        var position = positionDistances.Dequeue();
        long distance = distances[position];

        foreach (var direction in directions)
        {
            long newDistance = distance + 1;
            (int, int) newPosition = (
                position.Item1 + direction.Item1,
                position.Item2 + direction.Item2
            );

            char neighbor = maze[newPosition.Item1][newPosition.Item2];

            if (neighbor == '.' || neighbor == 'S')
            {
                if (
                    !distances.TryGetValue(newPosition, out long cachedDistance)
                    || newDistance < cachedDistance
                )
                {
                    distances[newPosition] = newDistance;
                    positionDistances.Enqueue(
                        newPosition,
                        newDistance + CalculateManhattanDistance(position, dst)
                    );
                }
            }
        }
    }

    return distances[dst];
}

long CalculateSectorSumsMultiplied(string[] maze)
{
    Stack<(int, int)> entryPoints = new();
    Stack<(int, int)> endPoints = new();
    long sectorSumsMultiplied = 1;
    long sectorSum = 1;
    int separatorIndex = 1;
    int previousEntryItem1 = 0;

    for (int i = 0; i <= maze.Length; ++i)
    {
        if (i == maze.Length || maze[i].Length == 0)
        {
            int goalIndex = i - 2;
            separatorIndex = i + 2;

            for (int j = 0; j < maze[goalIndex].Length; ++j)
            {
                if (maze[goalIndex][j] == 'S')
                {
                    endPoints.Push(new(goalIndex, j));
                }
            }
        }
        else if (i == separatorIndex)
        {
            for (int j = 0; j < maze[i].Length; ++j)
            {
                if (maze[i][j] == '@')
                {
                    entryPoints.Push(new(i, j));
                }
            }
        }
    }

    while (entryPoints.Count > 0)
    {
        var entryPoint = entryPoints.Pop();
        var endPoint = endPoints.Pop();

        if (previousEntryItem1 != entryPoint.Item1)
        {
            previousEntryItem1 = entryPoint.Item1;
            sectorSumsMultiplied *= sectorSum;
            sectorSum = 0;
        }

        long distanceToEnd = CalculateInstructionCount(maze, entryPoint, endPoint);

        sectorSum += distanceToEnd;
    }

    return sectorSumsMultiplied * sectorSum;
}

long CalculateInstructionCountBroadcast(
    string[] maze,
    (int, int)[] entryPoints,
    (int, int)[] endPoints
)
{
    Dictionary<(int, int)[], long> distances = new(new MyComparer());
    PriorityQueue<(int, int)[], long> positionsQueue = new();
    (int, int)[] directions = [new(-1, 0), new(1, 0), new(0, -1), new(0, 1)];

    distances[entryPoints] = 0;
    positionsQueue.Enqueue(entryPoints, 0);

    while (positionsQueue.Count != 0)
    {
        if (distances.ContainsKey(endPoints))
        {
            break;
        }

        var positions = positionsQueue.Dequeue();
        long distance = distances[positions];

        foreach (var direction in directions)
        {
            (int, int)[] newPositions = [.. positions];
            long newDistance = distance + 1;

            for (int i = 0; i < newPositions.Length; ++i)
            {
                (int, int) position = positions[i];
                (int, int) newPosition = (
                    position.Item1 + direction.Item1,
                    position.Item2 + direction.Item2
                );

                char neighbor = maze[newPosition.Item1][newPosition.Item2];

                if (neighbor == '.' || neighbor == 'S' || neighbor == '@')
                {
                    newPositions[i] = newPosition;
                }
            }

            if (
                !distances.TryGetValue(newPositions, out long cachedDistance)
                || newDistance < cachedDistance
            )
            {
                distances[newPositions] = newDistance;

                int heuristic = 0;
                for (int j = 0; j < newPositions.Length; ++j)
                {
                    int manhattanDistance = CalculateManhattanDistance(
                        newPositions[j],
                        endPoints[j]
                    );
                    if (manhattanDistance > heuristic)
                    {
                        heuristic = manhattanDistance;
                    }
                }

                positionsQueue.Enqueue(newPositions, newDistance + heuristic);
            }
        }
    }

    return distances[endPoints];
}

long CalculateSectorSumsMultipliedBroadcast(string[] maze)
{
    List<List<(int, int)>> sectorEndPoints = [];
    List<List<(int, int)>> sectorRobotPoints = [];
    long sectorSumsMultiplied = 1;
    int separatorIndex = 1;

    for (int i = 0; i <= maze.Length; ++i)
    {
        if (i == maze.Length || maze[i].Length == 0)
        {
            List<(int, int)> endPoints = [];
            int goalIndex = i - 2;
            separatorIndex = i + 2;

            for (int j = 0; j < maze[goalIndex].Length; ++j)
            {
                if (maze[goalIndex][j] == 'S')
                {
                    endPoints.Add(new(goalIndex, j));
                }
            }

            sectorEndPoints.Add(endPoints);
        }
        else if (i == separatorIndex)
        {
            List<(int, int)> entryPoints = [];

            for (int j = 0; j < maze[i].Length; ++j)
            {
                if (maze[i][j] == '@')
                {
                    entryPoints.Add(new(i, j));
                }
            }

            sectorRobotPoints.Add(entryPoints);
        }
    }

    for (int i = 0; i < sectorEndPoints.Count; ++i)
    {
        var entryPoints = sectorRobotPoints[i];
        var endPoints = sectorEndPoints[i];

        long sectorSum = CalculateInstructionCountBroadcast(maze, [.. entryPoints], [.. endPoints]);

        sectorSumsMultiplied *= sectorSum;
    }

    return sectorSumsMultiplied;
}

class MyComparer : IEqualityComparer<(int, int)[]>
{
    public bool Equals((int, int)[]? x, (int, int)[]? y)
    {
        if (x != null && y != null && x.Length == y.Length)
        {
            for (int i = 0; i < x.Length; ++i)
            {
                if (x[i] != y[i])
                {
                    return false;
                }
            }

            return true;
        }

        return false;
    }

    public int GetHashCode((int, int)[] x)
    {
        HashCode hashCode = new();

        foreach (var element in x)
        {
            hashCode.Add(element);
        }

        return hashCode.ToHashCode();
    }
}
