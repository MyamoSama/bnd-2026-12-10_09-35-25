using System.IO;
using UnityEditor;
using UnityEngine;

public static class TempSpriteGenerator
{
    private const string OutputFolder = "Assets/_Game/Art/TempSprites";

    [MenuItem("Tools/Game Dev/Generate Temp Floor & Wall Sprites")]
    public static void GenerateTempSprites()
    {
        if (!AssetDatabase.IsValidFolder(OutputFolder))
        {
            Directory.CreateDirectory(OutputFolder);
        }

        CreateSolidTilePng(
            Path.Combine(OutputFolder, "Temp_FloorSprite.png"),
            new Color(0.28f, 0.30f, 0.34f, 1f),
            new Color(0.22f, 0.24f, 0.28f, 1f),
            32
        );

        CreateSolidTilePng(
            Path.Combine(OutputFolder, "Temp_WallSprite.png"),
            new Color(0.55f, 0.45f, 0.35f, 1f),
            new Color(0.32f, 0.25f, 0.18f, 1f),
            32
        );

        AssetDatabase.Refresh();
        ConfigureSpriteImportSettings(Path.Combine(OutputFolder, "Temp_FloorSprite.png"), 32);
        ConfigureSpriteImportSettings(Path.Combine(OutputFolder, "Temp_WallSprite.png"), 32);
        AssetDatabase.Refresh();

        Debug.Log($"임시 스프라이트 생성 완료: {OutputFolder}");
    }

    private static void CreateSolidTilePng(string assetPath, Color fillColor, Color borderColor, int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool isBorder = (x == 0 || y == 0 || x == size - 1 || y == size - 1);
                tex.SetPixel(x, y, isBorder ? borderColor : fillColor);
            }
        }

        tex.Apply();
        File.WriteAllBytes(assetPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void ConfigureSpriteImportSettings(string assetPath, int pixelsPerUnit)
    {
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
}