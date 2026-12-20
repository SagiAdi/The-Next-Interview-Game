using System.Collections.Generic;
using UnityEngine;

// Spawns copies of the given prefabs (one is chosen at random) at free points inside an area,
// at a fixed interval. It never spawns inside a wall or on top of the player.
public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] prefabs;
    [SerializeField] private Vector2 areaMin = new Vector2(-6f, -3f);
    [SerializeField] private Vector2 areaMax = new Vector2(6f, 3f);
    [SerializeField] private float interval = 5f;
    [SerializeField] private int maxAlive = 4;

    [SerializeField, Tooltip("A new object needs this much free space around it.")]
    private float freeRadius = 0.5f;

    private readonly List<GameObject> alive = new List<GameObject>();
    private Vector2[] spawnPoints;
    private readonly List<Collider2D> overlaps = new List<Collider2D>();
    private ContactFilter2D solidOnly;
    private float timer;

    // How much free space a new object needs around it. A level can ask for more (for example so that nothing
    // appears in a narrow doorway).
    public float FreeRadius
    {
        get => freeRadius;
        set => freeRadius = value;
    }

    // The most objects this spawner creates in total (0 = no limit). The count of what was already created can be set,
    // so a spawner that is rebuilt in a new scene does not start from zero.
    public int MaxTotal { get; set; }

    public int TotalSpawned { get; set; }

    // The prefabs this spawner creates. A level can use them without the spawner, for example for the contacts.
    public GameObject[] Prefabs => prefabs;

    // Objects that were created and are still in the scene.
    public int Alive
    {
        get
        {
            alive.RemoveAll(item => item == null);
            return alive.Count;
        }
    }

    // Raised for every object right after it is created.
    public event System.Action<GameObject> Spawned;

    // Sets the area and the pace from the level map. maxAlive = 0 turns the spawner off.
    public void Configure(Vector2 min, Vector2 max, float spawnInterval, int maxObjects)
    {
        areaMin = min;
        areaMax = max;
        interval = spawnInterval;
        maxAlive = maxObjects;
        timer = Mathf.Min(timer, interval);
    }

    // Instead of one big rectangle, the objects appear around these points (a little to the side of each one).
    // Null = use the rectangle of Configure.
    public void SetSpawnPoints(Vector2[] centers)
    {
        spawnPoints = centers != null && centers.Length > 0 ? centers : null;
    }

    private void Awake()
    {
        solidOnly = new ContactFilter2D();
        solidOnly.useTriggers = false;
        timer = interval;
    }

    private void Update()
    {
        alive.RemoveAll(item => item == null);

        timer -= Time.deltaTime;
        bool noneLeft = MaxTotal > 0 && TotalSpawned >= MaxTotal;
        if (timer > 0f || noneLeft || prefabs == null || prefabs.Length == 0 || alive.Count >= maxAlive)
        {
            return;
        }

        timer = interval;
        SpawnAtFreePoint();
    }

    private Vector2 RandomPoint()
    {
        if (spawnPoints != null)
        {
            return spawnPoints[Random.Range(0, spawnPoints.Length)] + Random.insideUnitCircle * 0.35f;
        }

        return new Vector2(Random.Range(areaMin.x, areaMax.x), Random.Range(areaMin.y, areaMax.y));
    }

    private void SpawnAtFreePoint()
    {
        for (int attempt = 0; attempt < 20; attempt++)
        {
            Vector2 point = RandomPoint();
            if (Physics2D.OverlapCircle(point, freeRadius, solidOnly, overlaps) > 0)
            {
                continue;
            }

            GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
            GameObject spawned = Instantiate(prefab, point, Quaternion.identity, transform);
            alive.Add(spawned);
            TotalSpawned++;
            Spawned?.Invoke(spawned);
            return;
        }
    }
}
