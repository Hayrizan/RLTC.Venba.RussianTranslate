// Restore original atlas padding only on the verified cookbook Image slots.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Sprites;

namespace RTLC.Venba.RussianTranslate
{
    [DisallowMultipleComponent]
    internal sealed class BookPageInsets : BaseMeshEffect
    {
        private const int W=1835, H=1913;
        private static readonly HashSet<string> Confirmed = new HashSet<string>();
        private Image owner;
        private Sprite target;
        private string page;
        private Vector4 origin; // left, bottom, right endpoint, top endpoint in normalized coordinates

        internal static void BeforeSwap(Image image, Sprite source, Sprite replacement)
        {
            if (source == null || replacement == null || source == replacement ||
                image == null || image.overrideSprite != source ||
                !Scope(image, source.name) ||
                source.rect.width != W || source.rect.height != H ||
                source.texture == null || replacement.name != source.name + " (RTLC)") return;

            // Read native sprite metadata BEFORE assigning replacement. Never fabricate
            // padding: the exported atlas geometry is only a sanity check, not a fallback.
            Vector4 padding = DataUtility.GetPadding(source);
            if (!(padding.sqrMagnitude > 0f) ||
               !(DataUtility.GetPadding(replacement).sqrMagnitude <= 0.000001f) ||
               !Known(source, replacement, padding)) return;
            var effect = image.GetComponent<BookPageInsets>();
            if (effect == null) effect = image.gameObject.AddComponent<BookPageInsets>();
            effect.owner = image;
            effect.target = replacement;
            effect.page = source.name;
            effect.origin = new Vector4(padding.x/W, padding.y/H, (W-padding.z)/W, (H-padding.w)/H);
            // The imminent Image.sprite assignment already invalidates its vertices.
        }

        private static bool Scope(Image image, string name)
        {
            if (!image.gameObject.scene.IsValid() || image.name != "Image" ||
                image.type != Image.Type.Simple || image.useSpriteMesh || image.preserveAspect) return false;
            RectTransform rt = image.rectTransform;
            RectTransform parent = rt.parent as RectTransform;
            if (parent == null || parent.name != "Recipe"+name+"(Clone)" ||
                !Equal(parent.sizeDelta.x,14.5f) || !Equal(parent.sizeDelta.y,15.11f)) return false;
            return rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one &&
                   rt.offsetMin == Vector2.zero && rt.offsetMax == Vector2.zero &&
                   rt.localScale == Vector3.one;
        }

        private static bool Equal(float a, float b) { return Mathf.Abs(a-b) < 0.0001f; }

        private static bool Match(Sprite source, Sprite replacement, Vector4 p, string atlas, int w, int h, int x, int y)
        {
            return source.texture.name == atlas && replacement.rect.width==w && replacement.rect.height==h &&
                   p.x>=0 && p.y>=0 && p.z>=0 && p.w>=0 &&
                   Mathf.Abs(p.x-x)<=1f && Mathf.Abs(p.y-y)<=1f &&
                   Mathf.Abs(p.z-(W-w-x))<=1f && Mathf.Abs(p.w-(H-h-y))<=1f;
        }

        private static bool Known(Sprite source, Sprite replacement, Vector4 padding)
        {
            switch(source.name)
            {
                case "BiriyaniPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Biriyani-6ec15641", 1758, 1841, 4, 5);
                case "BiriyaniPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Biriyani-6ec15641", 1786, 1777, 0, 91);
                case "BiriyaniPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Biriyani-6ec15641", 1648, 1796, 57, 57);
                case "BiriyaniPage4": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Biriyani-6ec15641", 1652, 1453, 55, 403);
                case "ChickenFryPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_ChickenFry-5631f644", 1821, 1785, 3, 57);
                case "ChickenFryPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_ChickenFry-5631f644", 1746, 1811, 19, 74);
                case "ChickenFryPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_ChickenFry-5631f644", 1658, 1812, 56, 49);
                case "ChickenRasamPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_ChickenRasam-e68fa8e4", 1811, 1708, 24, 136);
                case "ChickenRasamPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_ChickenRasam-e68fa8e4", 1657, 1839, 57, 38);
                case "ChickenRasamPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_ChickenRasam-e68fa8e4", 1666, 855, 73, 1015);
                case "DosaPage1": return Match(source, replacement, padding, "sactx-1-4096x4096-DXT5-RecipeContent_Dosa-77b3d168", 1736, 1604, 44, 188);
                case "DosaPage2": return Match(source, replacement, padding, "sactx-1-4096x4096-DXT5-RecipeContent_Dosa-77b3d168", 1652, 1616, 84, 241);
                case "DosaPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Dosa-77b3d168", 1736, 1732, 46, 123);
                case "DosaPage4": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Dosa-77b3d168", 1736, 1866, 60, 1);
                case "DosaPage5": return Match(source, replacement, padding, "sactx-1-4096x4096-DXT5-RecipeContent_Dosa-77b3d168", 1649, 1489, 85, 424);
                case "DosaPage6": return Match(source, replacement, padding, "sactx-1-4096x4096-DXT5-RecipeContent_Dosa-77b3d168", 1747, 1541, 32, 298);
                case "DosaPage7": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Dosa-77b3d168", 1663, 1791, 84, 87);
                case "DosaPage8": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Dosa-77b3d168", 1637, 1725, 104, 99);
                case "DosaPage9": return Match(source, replacement, padding, "sactx-1-4096x4096-DXT5-RecipeContent_Dosa-77b3d168", 1636, 548, 99, 1279);
                case "FishFryPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_FishFry-9e8893dc", 1820, 1785, 0, 61);
                case "FishFryPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_FishFry-9e8893dc", 1637, 1770, 57, 83);
                case "FishFryPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_FishFry-9e8893dc", 1637, 989, 99, 864);
                case "IdliPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Idli-9b990e67", 1807, 1732, 28, 111);
                case "IdliPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Idli-9b990e67", 1657, 1830, 62, 71);
                case "IdliPage3": return Match(source, replacement, padding, "sactx-1-2048x2048-DXT5-RecipeContent_Idli-9b990e67", 1666, 1769, 71, 103);
                case "IdliPage4": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Idli-9b990e67", 1762, 1742, 9, 101);
                case "IdliPage5": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Idli-9b990e67", 1663, 1817, 73, 40);
                case "KadalaCurryPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_KadalaCurry-8dbab69c", 1787, 1611, 34, 175);
                case "KadalaCurryPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_KadalaCurry-8dbab69c", 1658, 1714, 71, 108);
                case "KadalaCurryPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_KadalaCurry-8dbab69c", 1644, 1756, 84, 90);
                case "KadalaCurryPage4": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_KadalaCurry-8dbab69c", 1635, 1499, 67, 324);
                case "MurukkuPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Murukku-6e0c3194", 1762, 1707, 73, 137);
                case "MurukkuPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Murukku-6e0c3194", 1647, 1746, 62, 103);
                case "MurukkuPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Murukku-6e0c3194", 1652, 1622, 65, 247);
                case "MuttonKolambuPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_MuttonKolambu-e3cfe9ae", 1760, 1844, 30, 1);
                case "MuttonKolambuPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_MuttonKolambu-e3cfe9ae", 1770, 1844, 33, 35);
                case "MuttonKolambuPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_MuttonKolambu-e3cfe9ae", 1648, 1396, 89, 443);
                case "PaniyaaramsPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Paniyaarams-9b832f9e", 1800, 1767, 0, 73);
                case "PaniyaaramsPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Paniyaarams-9b832f9e", 1677, 1816, 60, 49);
                case "PaniyaaramsPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Paniyaarams-9b832f9e", 1637, 476, 99, 1389);
                case "PuttuPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Puttu-373dded4", 1821, 1694, 14, 147);
                case "PuttuPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Puttu-373dded4", 1738, 1753, 48, 119);
                case "PuttuPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Puttu-373dded4", 1656, 1736, 74, 123);
                case "PuttuPage4": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Puttu-373dded4", 1643, 1725, 71, 123);
                case "RasamPage1": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Rasam-a708d7f9", 1758, 1492, 0, 347);
                case "RasamPage2": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Rasam-a708d7f9", 1789, 1863, 0, 50);
                case "RasamPage3": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Rasam-a708d7f9", 1648, 1762, 85, 75);
                case "RasamPage4": return Match(source, replacement, padding, "sactx-0-4096x4096-DXT5-RecipeContent_Rasam-a708d7f9", 1651, 244, 87, 1600);
                default: return false;
            }
        }

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive() || owner == null || target == null || owner.overrideSprite != target ||
                mesh.currentVertCount != 4 || mesh.currentIndexCount != 6 || !Scope(owner,page)) return;
            Rect r=owner.GetPixelAdjustedRect();
            if (!(r.width>0 && r.height>0)) return;
            UIVertex v = default(UIVertex);
            // Reject previously transformed or differently ordered quads before writing anything.
            for(int i=0;i<4;i++) {
                mesh.PopulateUIVertex(ref v,i);
                if (!Equal(v.position.x,i>=2?r.xMax:r.xMin) ||
                    !Equal(v.position.y,i==1||i==2?r.yMax:r.yMin)) return;
            }
            // Same XY as Image.GetDrawingDimensions(false), local texture UVs unchanged.
            // No writes to RectTransform, anchors, clipping, alpha, parent, or native texture.
            for(int i=0;i<4;i++) {
                mesh.PopulateUIVertex(ref v,i);
                var pos=v.position;
                pos.x=r.x+r.width*(i>=2?origin.z:origin.x);
                pos.y=r.y+r.height*(i==1||i==2?origin.w:origin.y);
                v.position=pos;
                mesh.SetUIVertex(v,i);
            }
            if (Confirmed.Add(page)) Plugin.Log.LogInfo("Cookbook native atlas layout: " + page + " " + origin.ToString("F4"));
        }
    }
}