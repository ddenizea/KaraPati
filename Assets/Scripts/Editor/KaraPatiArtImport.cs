using UnityEditor;
using UnityEngine;

namespace KaraPati.EditorTools
{
    /// <summary>
    /// Import settings for the hand-drawn pictures in Assets/Resources (Items, Cats, Icons, Customers, UI, Rooms):
    /// sprites, transparent edges kept clean, at most 256 px. With mipmaps, because many pictures are shown much smaller
    /// than they are drawn (a cat of 256 px standing 80 units tall) and would get jagged lines without them. Not for big
    /// room pictures: with mipmaps Unity cannot compress a picture whose sides are not powers of two, and a background
    /// then needs four to five times the memory.
    /// </summary>
    public class KaraPatiArtImport : AssetPostprocessor
    {
        const string Folder = "Assets/Resources/Items/";
        const string CatFolder = "Assets/Resources/Cats/";
        const string IconFolder = "Assets/Resources/Icons/";
        const string UiFolder = "Assets/Resources/UI/";   // stretchable button and panel shapes: never compressed
        const string RoomFolder = "Assets/Resources/Rooms/";   // room backgrounds and furniture: bigger pictures
        const string CustomerFolder = "Assets/Resources/Customers/";   // customers' walk / idle / happy frames

        // counts up when the settings below change, so that Unity imports the pictures again
        public override uint GetVersion() => 4;

        void OnPreprocessTexture()
        {
            bool ui = assetPath.StartsWith(UiFolder);
            bool room = assetPath.StartsWith(RoomFolder);
            if (!assetPath.StartsWith(Folder) && !assetPath.StartsWith(CatFolder) && !assetPath.StartsWith(IconFolder)
                && !assetPath.StartsWith(CustomerFolder) && !ui && !room) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100f;
            ti.GetSourceTextureWidthAndHeight(out int width, out int height);
            bool mipmaps = !ui && (!room || Mathf.Max(width, height) <= 256);
            ti.mipmapEnabled = mipmaps;
            if (mipmaps)
            {
                ti.filterMode = UnityEngine.FilterMode.Trilinear;   // no jump between two sizes while something grows or shrinks
                ti.mipMapBias = -0.5f;                              // rather a little too sharp than soft
            }
            else if (!ui)
            {
                ti.filterMode = FilterMode.Bilinear;
                ti.mipMapBias = 0f;
            }
            ti.alphaIsTransparency = true;
            ti.maxTextureSize = room ? 1024 : 256;
            ti.textureCompression = ui ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
            if (ui) ti.wrapMode = UnityEngine.TextureWrapMode.Clamp;
            if (room && !mipmaps) PackOddSizes(ti, width, height);
        }

        /// <summary>The usual format of Android packs blocks of 4 x 4 pixels and gives up, silently, when a side is not a
        /// multiple of 4. ASTC takes every size and needs the same memory.</summary>
        static void PackOddSizes(TextureImporter ti, int width, int height)
        {
            float shrink = Mathf.Min(1f, ti.maxTextureSize / (float)Mathf.Max(width, height));
            bool odd = Mathf.RoundToInt(width * shrink) % 4 != 0 || Mathf.RoundToInt(height * shrink) % 4 != 0;
            var android = ti.GetPlatformTextureSettings("Android");
            android.overridden = odd;
            android.maxTextureSize = ti.maxTextureSize;
            android.format = odd ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.Automatic;
            ti.SetPlatformTextureSettings(android);
        }
    }
}
