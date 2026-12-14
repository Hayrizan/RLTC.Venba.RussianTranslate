using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using MainMenu.RecipeBook;
using UnityEngine;
using UnityEngine.UI;

namespace RTLC.Venba.RussianTranslate
{
    // File suffixes are asset path IDs, NOT Unity runtime instance IDs.
    // Reject a similarly named sprite if its native texture or size differs.
    internal static class FinaleBindings
    {
        internal const string Recipe = "biriyaniLayerTryAgain copy";
        internal const string Atlas = "sactx-0-4096x4096-DXT5-BiriyaniRecipeTwo-fdb343b9";
        internal const string AtlasKey = Atlas + "-272314058691391529";
        internal const string PostersKey = "Background-4194399359310601203";
        internal const string TerraceAtlas = "sactx-0-8192x8192-DXT5-DosaTerrace-e265f6a0";
        internal const string PlaylistAtlas = "sactx-1-4096x4096-DXT5-DosaIntroShots-5c387d73";
        internal const string VisaKey = "JetFighter_Visa_RU";
        internal const string PhoneKey = "PhonePlaylist_RU";
        internal const string BusKey = "ChennaiBusBody_RU";
        internal const int PageWidth = 2480, PageHeight = 3508, PageOffset = 7, PageRows = 3495;

        internal static bool IsTarget(string name)
        {
            switch (name)
            {
                case "Salt": case "Background": case "KitchenBiriyani":
                case "TURMERIC": case "TURMERIC 1": case "TamarindPackage":
                case Recipe: case Recipe + "(Clone)": case "JetFighter":
                case "PhonePlaylist": case "ChennaiBusBody": return true;
                default: return false;
            }
        }

        internal static string Resolve(string name, string textureName, int w, int h, int tw, int th)
        {
            if (name == "JetFighter")
                return textureName == TerraceAtlas && w == 1850 && h == 1141 &&
                    tw == 8192 && th == 8192 ? VisaKey : null;
            if (name == "PhonePlaylist")
                return textureName == PlaylistAtlas && w == 3840 && h == 2400 &&
                    tw == 4096 && th == 4096 ? PhoneKey : null;
            if (name == "ChennaiBusBody")
                return textureName == TerraceAtlas && w == 2964 && h == 1226 &&
                    tw == 8192 && th == 8192 ? BusKey : null;
            if (name == Recipe || name == Recipe + "(Clone)")
                return textureName == Atlas && w == PageWidth && h == PageHeight &&
                    tw == 4096 && th == 4096 ? AtlasKey : null;
            if (textureName != name || w != tw || h != th) return null;
            switch (name)
            {
                case "Salt":
                    if (w == 298 && h == 605) return "Salt_Container";
                    if (w == 347 && h == 639) return "Salt_Silhouette";
                    return null;
                case "Background": return w == 4082 && h == 2295 ? PostersKey : null;
                case "KitchenBiriyani": return w == 3840 && h == 2160 ? name : null;
                case "TURMERIC": case "TURMERIC 1": return w == 456 && h == 681 ? name : null;
                case "TamarindPackage": return w == 1230 && h == 777 ? name : null;
                default: return null;
            }
        }
    }

    internal static class SpriteTranslations
    {
        private const string Prefix = "Sprite.";
        private const string Extension = ".png";
        private static readonly Assembly Assembly = typeof(SpriteTranslations).Assembly;
        private static readonly Dictionary<string, string> ResourcesByName = BuildIndex();
        private static readonly Dictionary<int, CacheEntry> Cache = new Dictionary<int, CacheEntry>();
        private static readonly List<SpriteRenderer> AnimatedMenuSprites = new List<SpriteRenderer>();

        private sealed class CacheEntry
        {
            public Sprite Original;
            public Sprite Localized;
        }

        private static Dictionary<string, string> BuildIndex()
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string resource in Assembly.GetManifestResourceNames())
            {
                if (!resource.StartsWith(Prefix, StringComparison.Ordinal) ||
                    !resource.EndsWith(Extension, StringComparison.OrdinalIgnoreCase) ||
                    resource.Length <= Prefix.Length + Extension.Length) continue;
                string name = resource.Substring(Prefix.Length, resource.Length - Prefix.Length - Extension.Length);
                result.Add(name, resource);
            }
            return result;
        }

        internal static int Count { get { return ResourcesByName.Count; } }

        internal static Sprite Replace(Sprite source)
        {
            if (source == null) return source;
            string key = source.name;
            bool exact = FinaleBindings.IsTarget(key);
            if (exact)
            {
                Texture2D native = source.texture;
                if (native == null) return source; // Addressables can still be binding its atlas.
                var frame = source.rect;
                key = FinaleBindings.Resolve(key, native.name, Mathf.RoundToInt(frame.width),
                    Mathf.RoundToInt(frame.height), native.width, native.height);
                if (key == null) return source;
            }
            else if (key == "Salt_Container" || key == "Salt_Silhouette" ||
                key == FinaleBindings.PostersKey || key == FinaleBindings.AtlasKey ||
                key == FinaleBindings.VisaKey || key == FinaleBindings.PhoneKey ||
                key == FinaleBindings.BusKey) return source;
            string resource;
            if (!ResourcesByName.TryGetValue(key, out resource)) return source;
            int id = source.GetInstanceID();
            CacheEntry memo;
            if (Cache.TryGetValue(id, out memo) && object.ReferenceEquals(memo.Original, source))
                return memo.Localized == null ? source : memo.Localized;
            bool radioFlyer = key == "FrontFlyer";
            bool recipeAtlas = key == FinaleBindings.AtlasKey;
            Texture2D texture = null;
            Sprite replacement = null;
            try
            {
                using (Stream stream = Assembly.GetManifestResourceStream(resource))
                {
                    if (stream == null || stream.Length < 24 || stream.Length > 67108864)
                        throw new InvalidDataException("Invalid PNG resource");
                    byte[] data = new byte[(int)stream.Length];
                    int offset = 0;
                    while (offset < data.Length)
                    {
                        int count = stream.Read(data, offset, data.Length - offset);
                        if (count == 0) throw new EndOfStreamException();
                        offset += count;
                    }
                    texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    texture.name = "RTLC " + source.name;
                    texture.hideFlags = HideFlags.HideAndDontSave;
                    if (!ImageConversion.LoadImage(texture, data, !radioFlyer && !recipeAtlas))
                        throw new InvalidDataException("PNG decode failed");
                    if (recipeAtlas)
                    {
                        Texture2D atlas = texture;
                        texture = UnpackRecipe(atlas);
                        UnityEngine.Object.Destroy(atlas);
                    }
                    if (radioFlyer)
                    {
                        Texture2D trimmed = texture;
                        texture = RestoreFlyerCanvas(source, trimmed);
                        UnityEngine.Object.Destroy(trimmed);
                    }
                    if (source.texture != null) texture.filterMode = source.texture.filterMode;
                    texture.wrapMode = TextureWrapMode.Clamp;
                    var rect = source.rect;
                    if (exact && (texture.width != rect.width || texture.height != rect.height))
                        throw new InvalidDataException("Localized PNG does not match the native sprite");
                    if (rect.width <= 0f || rect.height <= 0f || source.pixelsPerUnit <= 0f)
                        throw new InvalidDataException("Invalid original sprite geometry");
                    var pivot = new Vector2(source.pivot.x / rect.width, source.pivot.y / rect.height);
                    float sx = texture.width / rect.width;
                    float sy = texture.height / rect.height;
                    // RGBA review files can have fewer pixels than the game originals.
                    // Compensate for that resolution, without stretching the drawings
                    // or making slightly taller localized UI art exceed its source bounds.
                    float ppu = source.pixelsPerUnit * Mathf.Max(sx, sy);
                    Vector4 border = source.border;
                    border = new Vector4(border.x * sx, border.y * sy, border.z * sx, border.w * sy);
                    replacement = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), pivot,
                        ppu, 0, SpriteMeshType.FullRect, border);
                    if (replacement == null) throw new InvalidDataException("Sprite creation failed");
                    if (radioFlyer) RestoreFlyerMesh(source, replacement);
                    if (exact) RestoreNativeShape(source, replacement);
                    // Special matches also require the original texture name, so the
                    // RTLC texture cannot match twice even when the sprite keeps its name.
                    replacement.name = exact ? source.name : source.name + " (RTLC)";
                    replacement.hideFlags = HideFlags.HideAndDontSave;
                    Cache[id] = new CacheEntry { Original = source, Localized = replacement };
                    Plugin.Log.LogInfo("Russian sprite: " + source.name + (exact ? " -> " + key : ""));
                    return replacement;
                }
            }
            catch (Exception ex)
            {
                if (replacement != null) UnityEngine.Object.Destroy(replacement);
                if (texture != null) UnityEngine.Object.Destroy(texture);
                Cache[id] = new CacheEntry { Original = source, Localized = null };
                Plugin.Log.LogWarning("Sprite " + source.name + ": " + ex.Message);
                return source;
            }
        }

        // recipeassets/BiriyaniRecipeTwo has one unrotated tight entry. Both
        // textureRect.y and textureRectOffset.y include the same .0513167 fraction:
        // atlas pixels (x,y) map exactly to canvas (x,y+7) in bottom-up Unity rows.
        // Never scale the full atlas onto a sprite, nor write into a native texture.
        private static Texture2D UnpackRecipe(Texture2D atlas)
        {
            const int w = FinaleBindings.PageWidth, h = FinaleBindings.PageHeight;
            const int offset = FinaleBindings.PageOffset, rows = FinaleBindings.PageRows;
            if (atlas.width != 4096 || atlas.height != 4096 ||
                (atlas.format != TextureFormat.RGBA32 && atlas.format != TextureFormat.ARGB32 &&
                 atlas.format != TextureFormat.BGRA32))
                throw new InvalidDataException("Unexpected BiriyaniRecipeTwo atlas");
            Texture2D canvas = null;
            try
            {
                canvas = new Texture2D(w, h, atlas.format, false);
                canvas.name = "RTLC BiriyaniRecipeTwo";
                canvas.hideFlags = HideFlags.HideAndDontSave;
                // Views over existing texture storage: no managed 64 MiB image copies.
                var input = atlas.GetRawTextureData<Color32>();
                var output = canvas.GetRawTextureData<Color32>();
                for (int i = 0; i < offset * w; i++) output[i] = default(Color32);
                for (int i = (offset + rows) * w; i < h * w; i++) output[i] = default(Color32);
                for (int row = 0; row < rows; row++)
                    Unity.Collections.NativeArray<Color32>.Copy(input, row * 4096, output, (row + offset) * w, w);
                canvas.Apply(false, true);
                return canvas;
            }
            catch
            {
                if (canvas != null) UnityEngine.Object.Destroy(canvas);
                throw;
            }
        }

        private static void RestoreNativeShape(Sprite source, Sprite target)
        {
            CopyGeometry(source, target, source.vertices, source.triangles);
            int count = source.GetPhysicsShapeCount();
            if (count == 0) return;
            var shapes = new List<Vector2[]>(count);
            var points = new List<Vector2>();
            for (int i = 0; i < count; i++)
            {
                points.Clear();
                source.GetPhysicsShape(i, points);
                shapes.Add(points.ToArray());
            }
            target.OverridePhysicsShape(shapes);
        }

        // FrontFlyer.png is exported from the native tight texture rect, not the
        // full scene sprite rect. Its original alpha is unchanged by translation.
        // Restore the original canvas and the 539-vertex silhouette rather than a quad.
        private static Texture2D RestoreFlyerCanvas(Sprite source, Texture2D trimmed)
        {
            int width = Mathf.RoundToInt(source.rect.width);
            int height = Mathf.RoundToInt(source.rect.height);
            // This sprite is in a tight atlas. Match its verified original rect and PPU
            // and use its extracted textureRectOffset (bottom-left, rounded by extraction).
            const int x = 0, y = 24;
            if (width != 2048 || height != 1369 || Mathf.Abs(source.pixelsPerUnit - 79.178711f) > .01f ||
                trimmed.width != 2033 || trimmed.height != 1345 ||
                trimmed.width + x > width || trimmed.height + y > height)
                throw new InvalidDataException("Unexpected native FrontFlyer crop");
            Texture2D canvas = null;
            try
            {
                canvas = new Texture2D(width, height, TextureFormat.RGBA32, false);
                canvas.name = "RTLC FrontFlyer original bounds";
                canvas.hideFlags = HideFlags.HideAndDontSave;
                var raw = trimmed.GetPixels32();
                var padded = new Color32[width * height];
                for (int row = 0; row < trimmed.height; row++)
                    Array.Copy(raw, row * trimmed.width, padded, (y + row) * width + x, trimmed.width);
                canvas.SetPixels32(padded);
                canvas.Apply(false, true);
                return canvas;
            }
            catch
            {
                if (canvas != null) UnityEngine.Object.Destroy(canvas);
                throw;
            }
        }

        private static void RestoreFlyerMesh(Sprite source, Sprite target)
        {
            Vector2[] vertices = source.vertices;
            ushort[] triangles = source.triangles;
            if (vertices == null || vertices.Length != 539 || triangles == null || triangles.Length != 1611)
                throw new InvalidDataException("Unexpected native FrontFlyer silhouette");
            CopyGeometry(source, target, vertices, triangles);
        }

        private static void CopyGeometry(Sprite source, Sprite target, Vector2[] vertices, ushort[] triangles)
        {
            Vector2 pivot = source.pivot;
            float ppu = source.pixelsPerUnit;
            Rect rect = source.rect;
            for (int i = 0; i < vertices.Length; i++)
            {
                // Source uses pivot-relative world units. OverrideGeometry accepts
                // pixel coordinates from the bottom-left of the sprite rect.
                Vector2 v = vertices[i] * ppu + pivot;
                if (v.x < -.25f || v.y < -.25f || v.x > rect.width + .25f || v.y > rect.height + .25f)
                    throw new InvalidDataException("Unexpected vertex outside " + source.name);
                vertices[i] = new Vector2(Mathf.Clamp(v.x, 0, rect.width), Mathf.Clamp(v.y, 0, rect.height));
            }
            target.OverrideGeometry(vertices, triangles);
        }

        private static void Apply(SpriteRenderer renderer, bool trackAnimation = true)
        {
            if (renderer == null || !renderer.gameObject.scene.IsValid()) return;
            Sprite original = renderer.sprite;
            // Highlight/Shadow use Sprites-FlatColor, which fills the whole mesh
            // rather than sampling the translated art. They should stay native.
            if (original != null && original.name == "FrontFlyer" &&
                (renderer.gameObject.name == "Highlight" || renderer.gameObject.name == "Shadow" ||
                (renderer.sharedMaterial != null && renderer.sharedMaterial.name == "Sprites-FlatColor"))) return;
            // ClosedChapters starts at ChaptersSlightlyOpen1; Enter/Exit assign
            // ChaptersSlightlyOpen for just one frame. Register the renderer while
            // inactive, before that transition. OpenChapters is a static renderer.
            if (trackAnimation && original != null &&
                (original.name.StartsWith("DiscordCalltoAction", StringComparison.OrdinalIgnoreCase) ||
                 renderer.gameObject.name == "ClosedChapters") &&
                !AnimatedMenuSprites.Contains(renderer))
                AnimatedMenuSprites.Add(renderer);
            Sprite replacement = Replace(original);
            if (replacement != original) renderer.sprite = replacement;
        }

        internal static void RefreshAnimated()
        {
            for (int i = AnimatedMenuSprites.Count - 1; i >= 0; i--)
            {
                SpriteRenderer renderer = AnimatedMenuSprites[i];
                if (renderer == null) AnimatedMenuSprites.RemoveAt(i);
                else if (renderer.enabled && renderer.gameObject.activeInHierarchy) Apply(renderer, false);
            }
        }

        private static void Apply(Image renderer)
        {
            if (renderer == null || !renderer.gameObject.scene.IsValid()) return;
            Sprite original = renderer.sprite;
            Sprite replacement = Replace(original);
            if (replacement != original) { BookPageInsets.BeforeSwap(renderer, original, replacement); renderer.sprite = replacement; }
            original = renderer.overrideSprite;
            replacement = Replace(original);
            if (replacement != original) { BookPageInsets.BeforeSwap(renderer, original, replacement); renderer.overrideSprite = replacement; }
        }

        internal static void ApplyPage(GameObject page)
        {
            if (page == null) return;
            foreach (var renderer in page.GetComponentsInChildren<SpriteRenderer>(true)) Apply(renderer);
            foreach (var renderer in page.GetComponentsInChildren<Image>(true)) Apply(renderer);
        }

        internal static void Scan()
        {
            foreach (var renderer in UnityEngine.Resources.FindObjectsOfTypeAll<SpriteRenderer>()) Apply(renderer);
            foreach (var renderer in UnityEngine.Resources.FindObjectsOfTypeAll<Image>()) Apply(renderer);
        }
    }

    // Localized art is bound to the new live instance, not to the source
    // Addressables prefab. This avoids an English flash during page turns.
    [HarmonyPatch(typeof(RecipeBookController), "SetLeftPage")]
    internal static class RecipeArtLeftPage
    {
        private static bool Prepare()
        {
            return AccessTools.Method(typeof(RecipeBookController), "SetLeftPage", new[] { typeof(GameObject) }) != null &&
                AccessTools.Field(typeof(RecipeBookController), "leftPageGO") != null;
        }
        private static void Postfix(GameObject ___leftPageGO) { SpriteTranslations.ApplyPage(___leftPageGO); }
    }

    [HarmonyPatch(typeof(RecipeBookController), "SetRightPage")]
    internal static class RecipeArtRightPage
    {
        private static bool Prepare()
        {
            return AccessTools.Method(typeof(RecipeBookController), "SetRightPage", new[] { typeof(GameObject) }) != null &&
                AccessTools.Field(typeof(RecipeBookController), "rightPageGO") != null;
        }
        private static void Postfix(GameObject ___rightPageGO) { SpriteTranslations.ApplyPage(___rightPageGO); }
    }
}
