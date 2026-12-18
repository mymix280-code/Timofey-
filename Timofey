using UnityEngine;

public static class ProceduralTextures
{
    public static Texture2D CreateFabricTexture(Color baseColor, int size = 256)
    {
        var tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float weave = ((x % 4 == 0) ? 0.04f : 0f) + ((y % 4 == 0) ? 0.04f : 0f);
            float noise = Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.08f;
            Color c = baseColor * (0.92f + noise - weave);
            c.a = 1f;
            tex.SetPixel(x, y, c);
        }
        tex.Apply();
        return tex;
    }

    public static Texture2D CreateMinecraftHeadTexture(int size = 64)
    {
        var tex = new Texture2D(size, size) { filterMode = FilterMode.Point };
        Color skin = new Color(0.95f, 0.78f, 0.65f);
        Color brow = new Color(0.35f, 0.22f, 0.14f);
        Color eyeWhite = Color.white;
        Color pupil = new Color(0.12f, 0.14f, 0.25f);

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
            tex.SetPixel(x, y, skin);

        DrawBlock(tex, 12, 36, 12, 4, brow);
        DrawBlock(tex, 40, 36, 12, 4, brow);
        DrawBlock(tex, 14, 28, 8, 8, eyeWhite);
        DrawBlock(tex, 42, 28, 8, 8, eyeWhite);
        DrawBlock(tex, 18, 28, 4, 6, pupil);
        DrawBlock(tex, 42, 28, 4, 6, pupil);
        DrawBlock(tex, 24, 14, 16, 5, new Color(0.45f, 0.2f, 0.2f));

        tex.Apply();
        return tex;
    }

    private static void DrawBlock(Texture2D tex, int x0, int y0, int w, int h, Color col)
    {
        for (int y = y0; y < y0 + h; y++)
        for (int x = x0; x < x0 + w; x++)
            tex.SetPixel(x, y, col);
    }
}
