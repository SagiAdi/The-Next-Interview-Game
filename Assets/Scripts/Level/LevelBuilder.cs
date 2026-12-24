using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Builds the city from the map of the chosen level: floor and wall tiles, the job board, the people,
// the player start, the spawn areas, the camera and the mini map. It runs once when the City scene opens.
public class LevelBuilder : MonoBehaviour
{
    private static readonly Color CityColor = new Color(0.16f, 0.19f, 0.25f);
    private static readonly Color RoomColor = new Color(0.22f, 0.28f, 0.4f);
    private static readonly Color InterviewRoomColor = new Color(0.2f, 0.32f, 0.27f);
    private static readonly Color WallColor = new Color(0.5f, 0.5f, 0.6f);

    // Three tints of each floor, so the floor is not one flat color. A square always gets the same tint.
    private static readonly float[] Tints = { 0.94f, 1f, 1.06f };

    [SerializeField, Tooltip("Used when the City scene is played directly, without the menu.")]
    private LevelData defaultLevel;

    [SerializeField] private Transform player;
    [SerializeField] private JobBoardZone board;
    [SerializeField] private Spawner puzzleSpawner;
    [SerializeField] private Spawner contactSpawner;
    [SerializeField] private Spawner distractionSpawner;

    [SerializeField, Tooltip("A puzzle needs this much free space around it. More than half of a one-square doorway, so a puzzle never blocks a doorway.")]
    private float puzzleClearance = 0.9f;

    private Tile[] cityTiles;
    private Tile[] roomTiles;
    private Tile[] interviewTiles;
    private Tile wallTile;

    public LevelData Level { get; private set; }

    private void Awake()
    {
        Level = GameSession.Instance.SelectedLevel != null ? GameSession.Instance.SelectedLevel : defaultLevel;
        GameSession.Instance.SelectedLevel = Level;

        string error = Level.Layout.Validate();
        if (error != null)
        {
            Debug.LogError("Level '" + Level.displayName + "' is not valid: " + error);
        }

        cityTiles = MakeTiles(CityColor);
        roomTiles = MakeTiles(RoomColor);
        interviewTiles = MakeTiles(InterviewRoomColor);
        wallTile = MakeTile(PlaceholderArt.Wall, WallColor);

        puzzleSpawner.Spawned += OnPuzzleSpawned;

        BuildTiles(Level.Layout);
        PlaceObjects(Level.Layout);
        FitCamera(Level.Layout);
    }

    private void OnDestroy()
    {
        if (puzzleSpawner != null)
        {
            puzzleSpawner.Spawned -= OnPuzzleSpawned;
        }
    }

    // The level decides how hard its puzzles are.
    private void OnPuzzleSpawned(GameObject spawned)
    {
        if (spawned.TryGetComponent(out PuzzleStation station))
        {
            station.SetDifficultyRange(Level.puzzleMinDifficulty, Level.puzzleMaxDifficulty);
        }
    }

    private static Tile[] MakeTiles(Color color)
    {
        var tiles = new Tile[Tints.Length];
        for (int i = 0; i < tiles.Length; i++)
        {
            var tint = new Color(color.r * Tints[i], color.g * Tints[i], color.b * Tints[i], 1f);
            tiles[i] = MakeTile(PlaceholderArt.Floor, tint);
        }

        return tiles;
    }

    private static Tile MakeTile(Sprite sprite, Color color)
    {
        var tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;
        tile.color = color;
        tile.colliderType = Tile.ColliderType.Grid;
        return tile;
    }

    private void BuildTiles(LevelLayout layout)
    {
        var grid = new GameObject("Level Grid").AddComponent<Grid>();
        grid.transform.position = new Vector3(-layout.Width / 2f, -layout.Height / 2f, 0f);

        Tilemap floor = CreateTilemap(grid.transform, "Floor", -2);
        Tilemap walls = CreateTilemap(grid.transform, "Walls", 0);

        // The wall tiles are merged into one collider, so the player slides along them without catching on a joint.
        walls.gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        var tileCollider = walls.gameObject.AddComponent<TilemapCollider2D>();
        tileCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
        walls.gameObject.AddComponent<CompositeCollider2D>();

        for (int y = 0; y < layout.Height; y++)
        {
            for (int x = 0; x < layout.Width; x++)
            {
                // Row 0 is the top of the map, but the tilemap counts upwards from the bottom.
                var position = new Vector3Int(x, layout.Height - 1 - y, 0);
                char symbol = layout.At(new Cell(x, y));
                if (symbol == LevelLayout.Wall)
                {
                    walls.SetTile(position, wallTile);
                }
                else
                {
                    floor.SetTile(position, FloorTile(symbol, x, y));
                }
            }
        }
    }

    private Tile FloorTile(char symbol, int x, int y)
    {
        int variant = (int)((uint)(x * 73856093 ^ y * 19349663) % (uint)Tints.Length);
        switch (symbol)
        {
            case LevelLayout.Room:
                return roomTiles[variant];
            case LevelLayout.InterviewRoom:
            case LevelLayout.Board:
                return interviewTiles[variant];
            default:
                return cityTiles[variant];
        }
    }

    private static Tilemap CreateTilemap(Transform parent, string name, int sortingOrder)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tilemap = go.AddComponent<Tilemap>();
        go.AddComponent<TilemapRenderer>().sortingOrder = sortingOrder;
        return tilemap;
    }

    private void PlaceObjects(LevelLayout layout)
    {
        player.position = layout.CellCenter(layout.CellsOf(LevelLayout.Start)[0]);

        if (layout.TryGetBounds(LevelLayout.Board, out Vector2 boardMin, out Vector2 boardMax))
        {
            board.transform.position = (boardMin + boardMax) / 2f;
            board.transform.localScale = new Vector3(boardMax.x - boardMin.x, boardMax.y - boardMin.y, 1f);
            board.SetJobs(Level.jobs);
        }

        if (player.GetComponent<PlayerEffects>() == null)
        {
            player.gameObject.AddComponent<PlayerEffects>();
        }

        var map = new GameObject("Mini Map").AddComponent<MiniMap>();
        map.Build(layout, player);

        GameSession session = GameSession.Instance;
        if (session.IsRace)
        {
            // The puzzles of a race are shared. The spawner only lends its prefab.
            puzzleSpawner.Configure(Vector2.zero, Vector2.zero, 1f, 0);
            session.Race.EnterCity(layout, puzzleSpawner.Prefabs[0], map);
        }
        else
        {
            puzzleSpawner.FreeRadius = puzzleClearance;
            gameObject.AddComponent<PuzzleSupply>().Watch(puzzleSpawner, Level.puzzleSupply);
            Configure(puzzleSpawner, layout, LevelLayout.Room, Level.puzzleInterval, Level.puzzleMax);
        }

        Configure(distractionSpawner, layout, LevelLayout.DistractionZone, Level.distractionInterval, Level.distractionMax);
        distractionSpawner.SetSpawnPoints(CellCenters(layout, LevelLayout.DistractionZone));

        // The people are not spawned over and over: each one of the level is placed once, on a square of the map.
        // The contact spawner of the scene only lends its prefabs.
        contactSpawner.Configure(Vector2.zero, Vector2.zero, 1f, 0);
        var contactChannel = ScriptableObject.CreateInstance<ContactChannel>();
        gameObject.AddComponent<ContactPlacer>().Place(layout, Level.contacts, contactSpawner.Prefabs, contactChannel);
        new GameObject("Contact Panel").AddComponent<ContactPanel>().Listen(contactChannel);
    }

    private static Vector2[] CellCenters(LevelLayout layout, char symbol)
    {
        List<Cell> cells = layout.CellsOf(symbol);
        var centers = new Vector2[cells.Count];
        for (int i = 0; i < centers.Length; i++)
        {
            centers[i] = layout.CellCenter(cells[i]);
        }

        return centers;
    }

    // A map without a zone for this kind of object simply has none of them (for example no distractions in the tutorial).
    private static void Configure(Spawner spawner, LevelLayout layout, char zone, float interval, int maxAlive)
    {
        if (layout.TryGetSpawnArea(zone, out Vector2 min, out Vector2 max))
        {
            spawner.Configure(min, max, interval, maxAlive);
        }
        else
        {
            spawner.Configure(Vector2.zero, Vector2.zero, interval, 0);
        }
    }

    // A small map is always whole on the screen. A big one is shown close up and the camera follows the player.
    private void FitCamera(LevelLayout layout)
    {
        Camera camera = Camera.main;
        var follow = camera.GetComponent<CameraFollow>();
        if (follow == null)
        {
            follow = camera.gameObject.AddComponent<CameraFollow>();
        }

        follow.Configure(player, layout);
    }
}
