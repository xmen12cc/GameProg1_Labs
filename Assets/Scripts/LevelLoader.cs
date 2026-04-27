using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] Texture2D levelImage;
    [SerializeField] GameObject[] tilePrefabs; // assign in Inspector, index matches color
    [SerializeField] float tileSize = 1f;

    // Define which color maps to which prefab index
    // Order must match tilePrefabs array in Inspector
    Color[] colorMap;

    void Start()
    {
        colorMap = new Color[]
        {
            new Color(1f, 0f, 0f), // Red    → tilePrefabs[0]
            new Color(0f, 1f, 0f), // Green  → tilePrefabs[1]
            new Color(0f, 0f, 1f), // Blue   → tilePrefabs[2]
            new Color(1f, 1f, 0f), // Yellow → tilePrefabs[3]
            new Color(1f, 1f, 1f), // White  → tilePrefabs[4]
        };

        LoadLevel();
    }

    void LoadLevel()
    {
        int width  = levelImage.width;
        int height = levelImage.height;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Color pixel = levelImage.GetPixel(x, y);

                // Skip fully transparent pixels
                if (pixel.a == 0) continue;

                int prefabIndex = GetPrefabIndex(pixel);
                if (prefabIndex < 0) continue;

                Vector3 pos = new Vector3(x * tileSize, y * tileSize, 0f);
                Instantiate(tilePrefabs[prefabIndex], pos, Quaternion.identity);
            }
        }
    }

    int GetPrefabIndex(Color pixel)
    {
        for (int i = 0; i < colorMap.Length; i++)
        {
            if (ColorMatch(pixel, colorMap[i]))
                return i;
        }
        return -1; // no match
    }

    bool ColorMatch(Color a, Color b, float tolerance = 0.1f)
    {
        return Mathf.Abs(a.r - b.r) < tolerance &&
               Mathf.Abs(a.g - b.g) < tolerance &&
               Mathf.Abs(a.b - b.b) < tolerance;
    }
}