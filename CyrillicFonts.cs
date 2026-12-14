using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;

namespace RTLC.Venba.RussianTranslate
{
    internal static class CyrillicFont
    {
        private const string Alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private static readonly HashSet<int> Applied = new HashSet<int>();
        private static readonly Dictionary<string,TMP_FontAsset> Fallbacks = new Dictionary<string,TMP_FontAsset>();
        private static bool busy;

        internal static bool ContainsCyrillic(string text)
        {
            if (text == null) return false;
            foreach (char ch in text) if (ch >= '\u0400' && ch <= '\u04ff') return true;
            return false;
        }

        private static bool Complete(TMP_FontAsset font)
        {
            foreach (char ch in Alphabet) if (!font.HasCharacter((int)ch)) return false;
            return true;
        }

        internal static void Ensure() { EnsureAll(); }

        internal static void EnsureAll()
        {
            if (busy) return;
            foreach (TMP_FontAsset asset in Resources.FindObjectsOfTypeAll<TMP_FontAsset>()) EnsureAsset(asset);
        }

        internal static void EnsureAsset(TMP_FontAsset asset)
        {
            if (busy || asset == null || Applied.Contains(asset.GetInstanceID()) || asset.name.StartsWith("RTLC ",StringComparison.Ordinal)) return;
            busy = true;
            try
            {
                if (Complete(asset))
                {
                    Applied.Add(asset.GetInstanceID());
                    Plugin.Log.LogInfo("Font native Cyrillic: " + asset.name);
                    return;
                }
                string n = asset.name.ToLowerInvariant();
                string resource = n.Contains("lemon") ? "RTLC-Lemon-Cyrillic.otf" : n.Contains("bebas") && !n.Contains("book") ? "RTLC-Bebas-Cyrillic.otf" : null;
                TMP_FontAsset candidate;
                if (resource != null)
                {
                    if (!Fallbacks.TryGetValue(resource,out candidate) || candidate == null)
                    {
                        candidate = BuildStatic(asset, resource);
                        Fallbacks[resource] = candidate;
                    }
                }
                else
                {
                    Font source = asset.sourceFontFile;
                    if (source == null)
                    {
                        foreach (Font f in Resources.FindObjectsOfTypeAll<Font>())
                        {
                            if (f != null && asset.name.StartsWith(f.name,StringComparison.OrdinalIgnoreCase)) { source=f; break; }
                        }
                    }
                    if (source == null)
                    {
                        foreach (Font f in Resources.FindObjectsOfTypeAll<Font>())
                            if (f != null && f.name.IndexOf("Pangolin",StringComparison.OrdinalIgnoreCase)>=0) { source=f; break; }
                    }
                    if (source == null) source = Resources.GetBuiltinResource<Font>("Arial.ttf");
                    string key = source == null ? "Arial" : source.name;
                    if (!Fallbacks.TryGetValue(key,out candidate) || candidate == null)
                    {
                        if (source == null) source=Font.CreateDynamicFontFromOSFont("Arial",90);
                        candidate=TMP_FontAsset.CreateFontAsset(source);
                        string missing;
                        if (candidate == null || (!candidate.TryAddCharacters(Alphabet,out missing) && !string.IsNullOrEmpty(missing)))
                            throw new InvalidOperationException("Unable to populate Cyrillic for " + key);
                        candidate.name="RTLC " + key;
                        candidate.hideFlags=HideFlags.HideAndDontSave;
                        UnityEngine.Object.DontDestroyOnLoad(candidate);
                        Fallbacks[key]=candidate;
                    }
                }
                if (candidate == null || !Complete(candidate)) throw new InvalidOperationException("Incomplete Cyrillic atlas");
                if (asset.fallbackFontAssetTable==null) asset.fallbackFontAssetTable=new List<TMP_FontAsset>();
                if (!asset.fallbackFontAssetTable.Contains(candidate)) asset.fallbackFontAssetTable.Insert(0,candidate);
                Applied.Add(asset.GetInstanceID());
                Plugin.Log.LogInfo("Font Cyrillic 66/66: " + asset.name + " -> " + candidate.name);
            }
            catch(Exception e)
            {
                Applied.Add(asset.GetInstanceID());
                Plugin.Log.LogError("Font " + asset.name + ": " + e);
            }
            finally { busy=false; }
        }

        // The game uses Unity 2020's TextCore and static SDF assets. Build a
        // Cyrillic-only SDF from the locally generated OpenType contours in memory.
        private static TMP_FontAsset BuildStatic(TMP_FontAsset original,string resource)
        {
            byte[] data;
            using (Stream stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(resource))
            {
                if(stream==null) throw new FileNotFoundException(resource);
                using(var output=new MemoryStream()) { stream.CopyTo(output); data=output.ToArray(); }
            }
            FontEngine.InitializeFontEngine();
            int pointSize=90,padding=9,width=1024,height=1024;
            GlyphRenderMode renderMode=GlyphRenderMode.SDFAA;
            if(FontEngine.LoadFontFace(data,pointSize)!=FontEngineError.Success)
                throw new InvalidOperationException("TextCore could not load " + resource);
            var result=ScriptableObject.CreateInstance<TMP_FontAsset>();
            result.name="RTLC " + resource.Replace(".otf","");
            result.hideFlags=HideFlags.HideAndDontSave;
            AccessTools.Field(typeof(TMP_FontAsset),"m_Version").SetValue(result,"1.1.0");
            AccessTools.Field(typeof(TMP_FontAsset),"m_FaceInfo").SetValue(result,FontEngine.GetFaceInfo());
            AccessTools.Field(typeof(TMP_FontAsset),"m_AtlasWidth").SetValue(result,width);
            AccessTools.Field(typeof(TMP_FontAsset),"m_AtlasHeight").SetValue(result,height);
            AccessTools.Field(typeof(TMP_FontAsset),"m_AtlasPadding").SetValue(result,padding);
            AccessTools.Field(typeof(TMP_FontAsset),"m_AtlasRenderMode").SetValue(result,renderMode);
            result.atlasPopulationMode=AtlasPopulationMode.Static;
            var atlas=new Texture2D(width,height,TextureFormat.Alpha8,false);
            atlas.name=result.name+" Atlas"; atlas.hideFlags=HideFlags.HideAndDontSave;
            atlas.LoadRawTextureData(new byte[width*height]); atlas.Apply(false,false);
            result.atlasTextures=new[]{atlas};
            var free=new List<GlyphRect>{new GlyphRect(0,0,width-1,height-1)};
            var used=new List<GlyphRect>();
            var pack=AccessTools.Method(typeof(FontEngine),"TryAddGlyphToTexture",new[]{typeof(uint),typeof(int),typeof(GlyphPackingMode),typeof(List<GlyphRect>),typeof(List<GlyphRect>),typeof(GlyphRenderMode),typeof(Texture2D),typeof(Glyph).MakeByRefType()});
            if(pack==null) throw new MissingMethodException("FontEngine.TryAddGlyphToTexture");
            foreach(char ch in Alphabet)
            {
                uint index;
                if(!FontEngine.TryGetGlyphIndex(ch,out index)||index==0) throw new InvalidOperationException("Missing "+ch);
                object[] args={index,padding,GlyphPackingMode.BestShortSideFit,free,used,renderMode,atlas,null};
                if(!(bool)pack.Invoke(null,args)) throw new InvalidOperationException("Cannot pack "+ch);
                var glyph=(Glyph)args[7];
                result.glyphTable.Add(glyph);
                result.characterTable.Add(new TMP_Character(ch,result,glyph));
            }
            atlas.Apply(false,false);
            var material=new Material(original.material);
            material.name=result.name+" Material"; material.hideFlags=HideFlags.HideAndDontSave;
            material.mainTexture=atlas;
            material.SetFloat("_TextureWidth",width); material.SetFloat("_TextureHeight",height);
            material.SetFloat("_GradientScale",padding+1);
            result.material=material;
            result.ReadFontAssetDefinition();
            UnityEngine.Object.DontDestroyOnLoad(result);
            return result;
        }
    }

    [HarmonyPatch(typeof(VenbaYarnExtra.Core.Infrastructure.ActorFonts),"GetActorFont")]
    internal static class ActorFontPatch
    {
        private static void Postfix(TMP_FontAsset __result) { CyrillicFont.EnsureAsset(__result); }
    }
}
