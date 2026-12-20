using UnityEngine;

// Simple white shapes made at runtime (no image files needed). Objects tint them with their color.
// The two static fields are only a cache, so each shape is created once.
public static class PlaceholderArt
{
    private static Sprite square;
    private static Sprite circle;
    private static Sprite arrowDown;
    private static Sprite floor;
    private static Sprite wall;

    public static Sprite Square
    {
        get
        {
            if (square == null)
            {
                var texture = new Texture2D(4, 4);
                var pixels = new Color[16];
                for (int i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = Color.white;
                }

                texture.SetPixels(pixels);
                texture.filterMode = FilterMode.Point;
                texture.Apply();
                square = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            }

            return square;
        }
    }

    public static Sprite Circle
    {
        get
        {
            if (circle == null)
            {
                const int size = 64;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                texture.filterMode = FilterMode.Bilinear;

                Vector2 center = new Vector2(size / 2f, size / 2f);
                float radius = size / 2f - 1f;
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                        byte alpha = (byte)(Mathf.Clamp01(radius - distance + 0.5f) * 255f);
                        pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                    }
                }

                texture.SetPixels32(pixels);
                texture.Apply();

                // 64 pixels per unit: the circle is exactly 1 world unit wide, like the square.
                circle = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }

            return circle;
        }
    }

    // A triangle that points down, used by the tutorial to mark where to go.
    public static Sprite ArrowDown
    {
        get
        {
            if (arrowDown == null)
            {
                const int size = 64;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    // Row 0 is the bottom, so the tip is at the bottom: the triangle gets narrower going down.
                    float halfWidth = (y / (float)(size - 1)) * (size / 2f);
                    for (int x = 0; x < size; x++)
                    {
                        bool inside = Mathf.Abs(x + 0.5f - size / 2f) <= halfWidth;
                        pixels[y * size + x] = inside ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
                    }
                }

                texture.SetPixels32(pixels);
                texture.Apply();
                arrowDown = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            }

            return arrowDown;
        }
    }

    // A floor tile: white, so a tile tints it. It has a darker edge on two sides and a few specks, like paving stones.
    public static Sprite Floor
    {
        get
        {
            if (floor == null)
            {
                const int size = 16;
                var pixels = new Color32[size * size];
                uint seed = 12345u;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float v = 1f;
                        if (x == 0 || y == 0)
                        {
                            v = 0.9f;
                        }

                        seed = seed * 1664525u + 1013904223u;
                        if ((seed >> 24) % 24 == 0)
                        {
                            v *= 0.95f;
                        }

                        byte b = (byte)(v * 255f);
                        pixels[y * size + x] = new Color32(b, b, b, 255);
                    }
                }

                floor = MakeTileSprite(pixels, size);
            }

            return floor;
        }
    }

    // A wall tile: white bricks with dark joints and a light top edge.
    public static Sprite Wall
    {
        get
        {
            if (wall == null)
            {
                const int size = 16;
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    int row = y / 4;
                    for (int x = 0; x < size; x++)
                    {
                        float v = 0.82f + 0.07f * ((row + x / 8) % 2);
                        bool horizontalJoint = y % 4 == 0;
                        bool verticalJoint = (x + (row % 2) * 4) % 8 == 0;
                        if (horizontalJoint || verticalJoint)
                        {
                            v = 0.58f;
                        }

                        if (y == size - 1)
                        {
                            v = 1f;
                        }

                        byte b = (byte)(v * 255f);
                        pixels[y * size + x] = new Color32(b, b, b, 255);
                    }
                }

                wall = MakeTileSprite(pixels, size);
            }

            return wall;
        }
    }

    private static Sprite MakeTileSprite(Color32[] pixels, int size)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixels32(pixels);
        texture.Apply();

        // 16 pixels per unit: the tile is exactly one square of the map.
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
