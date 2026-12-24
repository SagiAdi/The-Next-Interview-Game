using UnityEngine;
using UnityEngine.UI;

// A small map in the corner of the city screen. It shows the walls, the puzzle room and the interview room with
// their names, and where the player is. It does NOT show the people: finding them is part of the game.
public class MiniMap : MonoBehaviour
{
    private static readonly Color WallColor = new Color(0.62f, 0.64f, 0.72f);
    private static readonly Color CityColor = new Color(0.16f, 0.19f, 0.26f);
    private static readonly Color PuzzleRoomColor = new Color(0.3f, 0.5f, 0.95f);
    private static readonly Color InterviewRoomColor = new Color(0.25f, 0.72f, 0.5f);
    private static readonly Color BoardColor = new Color(0.95f, 0.95f, 1f);

    private const float MaxWidth = 340f;
    private const float MaxHeight = 200f;
    private const float MaxPixelsPerSquare = 12f;
    private const float Border = 6f;

    private LevelLayout layout;
    private Transform player;
    private RectTransform marker;
    private RectTransform mapRect;
    private Vector2 size;
    private RectTransform secondMarker;
    private Transform secondTarget;
    private System.Func<bool> secondIsVisible;

    // One pixel for every square of the map. Row 0 of a texture is the bottom, row 0 of the map is the top.
    // The squares for contacts and distractions look like city floor, so they do not give anything away.
    public static Texture2D BuildTexture(LevelLayout layout)
    {
        var texture = new Texture2D(layout.Width, layout.Height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < layout.Height; y++)
        {
            for (int x = 0; x < layout.Width; x++)
            {
                texture.SetPixel(x, layout.Height - 1 - y, ColorOf(layout.At(new Cell(x, y))));
            }
        }

        texture.Apply();
        return texture;
    }

    public static Color ColorOf(char symbol)
    {
        switch (symbol)
        {
            case LevelLayout.Wall:
                return WallColor;
            case LevelLayout.Room:
                return PuzzleRoomColor;
            case LevelLayout.InterviewRoom:
                return InterviewRoomColor;
            case LevelLayout.Board:
                return BoardColor;
            default:
                return CityColor;
        }
    }

    public void Build(LevelLayout levelLayout, Transform followed)
    {
        layout = levelLayout;
        player = followed;

        float pixels = Mathf.Min(MaxPixelsPerSquare, Mathf.Floor(Mathf.Min(MaxWidth / layout.Width, MaxHeight / layout.Height)));
        pixels = Mathf.Max(2f, pixels);
        size = new Vector2(layout.Width * pixels, layout.Height * pixels);

        Canvas canvas = UIBuilder.CreateCanvas("Mini Map", 2);
        RectTransform frame = UIBuilder.CreatePanel(canvas.transform, new Color(0f, 0f, 0f, 0.85f), size + Vector2.one * Border * 2f, Vector2.zero, "Frame");
        UIBuilder.PinToCorner(frame, Vector2.one, new Vector2(-24f, -24f));

        var image = new GameObject("Map", typeof(RectTransform)).AddComponent<RawImage>();
        image.texture = BuildTexture(layout);
        image.raycastTarget = false;
        mapRect = image.rectTransform;
        mapRect.SetParent(frame, false);
        mapRect.sizeDelta = size;
        mapRect.anchoredPosition = Vector2.zero;

        AddLabel("PUZZLES", LevelLayout.Room);
        AddLabel("INTERVIEWS", layout.CellsOf(LevelLayout.InterviewRoom).Count > 0 ? LevelLayout.InterviewRoom : LevelLayout.Board);

        marker = CreateMarker(new Color(1f, 0.85f, 0.2f), "You");
    }

    // Shows one more character on the map, for example the rival in a race.
    public void AddMarker(Transform target, Color color, System.Func<bool> isVisible)
    {
        secondTarget = target;
        secondIsVisible = isVisible;
        secondMarker = CreateMarker(color, "Rival");
    }

    private RectTransform CreateMarker(Color color, string markerName)
    {
        RectTransform created = UIBuilder.CreatePanel(mapRect, color, new Vector2(14f, 14f), Vector2.zero, markerName);
        created.GetComponent<Image>().sprite = PlaceholderArt.Circle;
        created.GetComponent<Image>().raycastTarget = false;
        return created;
    }

    private void AddLabel(string text, char zone)
    {
        if (!layout.TryGetBounds(zone, out Vector2 min, out Vector2 max))
        {
            return;
        }

        Vector2 spot = ToMapPixels((min + max) / 2f);
        Text label = UIBuilder.CreateText(mapRect, text, 20, spot, new Vector2(170f, 30f));
        label.fontStyle = FontStyle.Bold;
        label.gameObject.AddComponent<Outline>().effectColor = Color.black;
    }

    private Vector2 ToMapPixels(Vector2 world)
    {
        Vector2 normalized = layout.ToNormalized(world);
        return new Vector2((normalized.x - 0.5f) * size.x, (normalized.y - 0.5f) * size.y);
    }

    private void LateUpdate()
    {
        if (secondMarker != null)
        {
            bool visible = secondTarget != null && secondIsVisible();
            secondMarker.gameObject.SetActive(visible);
            if (visible)
            {
                secondMarker.anchoredPosition = ToMapPixels(secondTarget.position);
            }
        }

        if (marker == null || player == null)
        {
            return;
        }

        marker.anchoredPosition = ToMapPixels(player.position);

        // The marker breathes a little, so the eye finds it at once.
        float pulse = 1f + 0.2f * Mathf.Sin(Time.unscaledTime * 6f);
        marker.localScale = new Vector3(pulse, pulse, 1f);
    }
}
