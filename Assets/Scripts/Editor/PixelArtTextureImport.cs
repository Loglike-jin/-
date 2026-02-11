using UnityEngine;
using UnityEditor;

/// <summary>
/// Assets/Sprite 폴더 안의 텍스처는 픽셀아트용으로 자동 임포트.
/// Filter Mode = Point(깨끗한 픽셀), 압축 최소화로 깨짐 방지.
/// </summary>
public class PixelArtTextureImport : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Sprite")) return;

        var importer = (TextureImporter)assetImporter;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        
        // 텍스처 크기에 맞춰 Pixels Per Unit 자동 설정
        // 예: 32x32 픽셀 → PPU = 32, 16x16 픽셀 → PPU = 16
        // 이미 임포트된 텍스처가 있으면 크기 확인
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (texture != null)
        {
            int width = texture.width;
            int height = texture.height;
            
            // 정사각형이면 한 변 크기를 PPU로 설정
            if (width == height)
            {
                importer.spritePixelsPerUnit = width;
            }
            // 정사각형이 아니면 가로 크기를 PPU로 설정 (타일이 가로로 배치된 경우를 가정)
            else
            {
                importer.spritePixelsPerUnit = width;
            }
        }
    }

    [MenuItem("Tools/타로 로그라이크/픽셀아트: Sprite 폴더 다시 임포트")]
    public static void ReimportSpriteFolder()
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Sprite" });
        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path)) continue;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        AssetDatabase.Refresh();
        Debug.Log($"Sprite 폴더 텍스처 {guids.Length}개 픽셀아트 설정으로 다시 임포트했습니다.");
    }
}
