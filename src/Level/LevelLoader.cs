using Platformer2D.Physics;

namespace Platformer2D.Level;

public class LevelLoader
{
    private static readonly Dictionary<char, TileType> CharMap = new()
    {
        ['.'] = TileType.Empty,
        ['#'] = TileType.Solid,
        ['T'] = TileType.OneWay,
        ['X'] = TileType.Spike,
        ['P'] = TileType.Spawn,
        ['E'] = TileType.Exit,
    };

    public LevelData LoadFromFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Level file not found: {path}");
        return LoadFromString(File.ReadAllText(path));
    }

    public LevelData LoadFromString(string content)
    {
        var lines = content
            .Split('\n')
            .Select(l => l.TrimEnd('\r'))
            .Where(l => l.Length > 0)
            .ToList();

        var level = new LevelData();
        var gridLines = new List<string>();

        foreach (var line in lines)
        {
            if (line.StartsWith("name="))
                level.Name = line[5..];
            else if (line.StartsWith("tilesize="))
                level.TileSize = int.Parse(line[9..]);
            else
                gridLines.Add(line);
        }

        if (gridLines.Count == 0)
            throw new InvalidDataException("Level has no tile grid.");

        level.Height = gridLines.Count;
        level.Width  = gridLines.Max(l => l.Length);
        level.Tiles  = new TileType[level.Height, level.Width];

        for (int row = 0; row < level.Height; row++)
        {
            var rowStr = gridLines[row];
            for (int col = 0; col < level.Width; col++)
            {
                char c = col < rowStr.Length ? rowStr[col] : '.';

                if (!CharMap.TryGetValue(c, out var tile))
                    tile = TileType.Empty;

                level.Tiles[row, col] = tile;

                float wx = col * level.TileSize;
                float wy = row * level.TileSize;

                if (tile == TileType.Spawn)
                    level.SpawnPoint = new Vector2(wx, wy);
                else if (tile == TileType.Exit)
                    level.ExitPoint = new Vector2(wx, wy);
            }
        }

        return level;
    }

    // COMPILE ERROR 4: method is declared to return 'LevelData' but the body
    // builds and returns a List<PhysicsBody>. Return type and actual return value
    // are completely incompatible types.
    public LevelData BuildColliders(LevelData level, Physics.PhysicsEngine engine)
    {
        var bodies = new List<Physics.PhysicsBody>();
        int ts = level.TileSize;

        for (int row = 0; row < level.Height; row++)
        {
            for (int col = 0; col < level.Width; col++)
            {
                var tile = level.GetTile(col, row);
                if (tile == TileType.Solid || tile == TileType.OneWay || tile == TileType.Spike)
                {
                    var body = engine.CreateBody(col * ts, row * ts, ts, ts, isStatic: true);
                    body.Tag      = tile.ToString();
                    body.UserData = tile;
                    bodies.Add(body);
                }
            }
        }

        return bodies;
    }
}
