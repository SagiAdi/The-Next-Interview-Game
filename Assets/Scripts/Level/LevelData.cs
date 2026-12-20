using UnityEngine;

// One level: its map, the jobs on its board and how crowded it is.
// Create more with: Right click > Create > Next Interview > Level. The assets live in Assets/Resources/Levels.
[CreateAssetMenu(menuName = "Next Interview/Level")]
public class LevelData : ScriptableObject
{
    [Tooltip("The order in the level menu (0 = the tutorial).")]
    public int order;

    public string displayName = "Level";

    [Tooltip("The first level shows the story and the guide arrows.")]
    public bool tutorial;

    [Tooltip("One text line per row. Symbols: # wall, . city, comma puzzle room, i interview room, P start, J job board, c a place for a contact, d distractions.")]
    public string[] rows;

    [Tooltip("The jobs on the job board of this level.")]
    public JobOffer[] jobs;

    [TextArea, Tooltip("The back story. One page per item. Leave empty for no story.")]
    public string[] storyPages;

    [Header("Goal")]
    [Tooltip("The salary per month that all the jobs the player gets must give together. Reaching it wins the round. 0 = one job is enough.")]
    public int salaryGoal = 0;

    [Header("People")]
    [Tooltip("The people who hide in the city. Each one stands on one of the 'c' squares of the map, picked again every round.")]
    public ContactProfile[] contacts;

    [Header("Round")]
    [Tooltip("Length of the round in seconds. 0 = use the number from GameSettings.")]
    public float roundSeconds = 0f;

    [Tooltip("How many puzzles appear in the whole round (each one can be answered once). 0 = no limit.")]
    public int puzzleSupply = 0;

    [Header("How crowded")]
    [Tooltip("How many puzzles stand in the puzzle room at the same time.")]
    public int puzzleMax = 4;
    public float puzzleInterval = 5f;

    [Range(1, 3), Tooltip("The easiest puzzle of this level (1 = easy, 3 = hard).")]
    public int puzzleMinDifficulty = 1;

    [Range(1, 3), Tooltip("The hardest puzzle of this level. Harder puzzles give more project points.")]
    public int puzzleMaxDifficulty = 3;

    public int distractionMax = 3;
    public float distractionInterval = 12f;

    private LevelLayout layout;

    // Built once from the rows. Throws a clear error when the rows are not a valid map.
    public LevelLayout Layout
    {
        get
        {
            if (layout == null)
            {
                layout = new LevelLayout(rows);
            }

            return layout;
        }
    }

    private void OnValidate()
    {
        layout = null; // the rows may have been edited in the Inspector
    }
}
