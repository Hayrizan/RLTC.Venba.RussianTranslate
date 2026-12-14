using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Text.RegularExpressions;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RTLC.Venba.RussianTranslate
{
    internal static class IngredientLabels
    {
        private static readonly FieldInfo Title = AccessTools.Field(typeof(IngredientPromptDisplay),"recipeTitleText");
        private static readonly FieldInfo Info = AccessTools.Field(typeof(IngredientPromptDisplay),"infoContainer");
        private static readonly FieldInfo OverrideZ = AccessTools.Field(typeof(IngredientPromptDisplay),"shouldOverrideZ");
        private static readonly FieldInfo ZPosition = AccessTools.Field(typeof(IngredientPromptDisplay),"zPositionOverride");
        private static readonly Dictionary<string,string> Labels = Load();

        private static Dictionary<string,string> Load()
        {
            var labels = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("IngredientLabels.xml"))
            {
                var xml = new XmlDocument();
                xml.XmlResolver = null;
                xml.Load(stream);
                foreach(XmlElement entry in xml.DocumentElement.ChildNodes)
                    labels[Key(entry.GetAttribute("key"))] = entry.InnerText;
            }
            return labels;
        }

        private static string Key(string value) { return Regex.Replace(value.Trim(), @"[\s_-]+", ""); }

        internal static string Translate(string value)
        {
            if(string.IsNullOrWhiteSpace(value)) return value;
            string ru;
            if(Labels.TryGetValue(Key(value),out ru))
                return value == value.ToUpperInvariant() ? ru.ToUpperInvariant() : ru;
            return Plugin.TryGetLabel(value,out ru) ? ru : value;
        }

        internal static bool Display(IngredientPromptDisplay display, IngredientPromptDisplayData data)
        {
            Text text = Title.GetValue(display) as Text;
            if (text == null) return false;
            var bounds=display.GetComponent<IngredientPromptBounds>();
            if(bounds==null) bounds=display.gameObject.AddComponent<IngredientPromptBounds>();
            bounds.Title=text;
            if(!bounds.Initialize()) return false;
            // Same position and info-button state as the original Display,
            // without its queued delayed reactivation after a rapid Hide.
            Vector3 position=data.Position;
            if((bool)OverrideZ.GetValue(display))position.z=(float)ZPosition.GetValue(display);
            display.transform.SetPositionAndRotation(position,Quaternion.identity);
            var info=Info.GetValue(display) as GameObject;
            if(info!=null)info.SetActive(data.ShowInfo);
            display.gameObject.SetActive(true);
            bounds.SetLabel(data.Text ?? string.Empty);
            return true;
        }

    }

    // The native assets reuse "Cooker" for different pieces of equipment.
    // Read the original item's enum before data is sent to the tooltip.
    [HarmonyPatch(typeof(CookingItem), "Awake")]
    internal static class CookerContextPatch
    {
        private static bool Prepare()
        {
            return AccessTools.Field(typeof(CookingItem), "ingredientPromptDisplayData") != null;
        }

        private static void Postfix(CookingItem __instance, ref IngredientPromptDisplayData ___ingredientPromptDisplayData)
        {
            if (!string.Equals(___ingredientPromptDisplayData.Text, "Cooker", StringComparison.OrdinalIgnoreCase)) return;
            if (__instance.Ingredient == Ingredient.IdliCooker)
                ___ingredientPromptDisplayData.Text = IngredientLabels.Translate("IdliCooker");
            else if (__instance.Ingredient == Ingredient.Pan)
                ___ingredientPromptDisplayData.Text = IngredientLabels.Translate("Pan");
            else if (__instance.Ingredient == Ingredient.Cooker &&
                string.Equals(__instance.gameObject.name, "DutchOven", StringComparison.Ordinal))
                ___ingredientPromptDisplayData.Text = "Чугунная кастрюля";
        }
    }

    [HarmonyPatch(typeof(IngredientPromptDisplay),"Display")]
    internal static class IngredientDisplayPatch
    {
        private static bool Prefix(IngredientPromptDisplay __instance, ref IngredientPromptDisplayData __0)
        {
            string original=__0.Text;
            __0.Text=IngredientLabels.Translate(original);
            if(CyrillicFont.ContainsCyrillic(__0.Text)) __0.Text=__0.Text.ToUpperInvariant();
            return !IngredientLabels.Display(__instance,__0);
        }
    }

    // Measure one fixed-size SDF line. Its rect and layout metrics are the
    // single source of width; the native group adds the original paper padding.
    public sealed class IngredientPromptBounds : MonoBehaviour
    {
        internal Text Title;
        private TextMeshProUGUI label;
        private LayoutElement layout;
        private RectTransform root;
        private float originalSize;
        private string current;
        private readonly Vector3[] corners=new Vector3[4];

        internal bool Initialize()
        {
            if(Title==null)return false;
            if(label==null)
            {
                TMP_FontAsset font=null;
                foreach(var candidate in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
                    if(candidate!=null&&candidate.name.IndexOf("DK Lemon Yellow Sun",StringComparison.OrdinalIgnoreCase)>=0)
                    {font=candidate;break;}
                if(font==null)return false;
                CyrillicFont.EnsureAsset(font);
                root=transform as RectTransform;
                if(root==null)return false;
                originalSize=Title.fontSize;
                Color originalColor=Title.color;
                var child=new GameObject("RTLC Ingredient Text",typeof(RectTransform));
                child.transform.SetParent(Title.transform,false);
                var rect=(RectTransform)child.transform;
                rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;
                rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;
                label=child.AddComponent<TextMeshProUGUI>();
                label.font=font;
                label.raycastTarget=false;
                label.alignment=TextAlignmentOptions.Center;
                label.enableWordWrapping=false;
                label.overflowMode=TextOverflowModes.Overflow;
                label.enableAutoSizing=false;
                label.fontSize=originalSize;
                label.color=originalColor;
                // Supply the paper's preferred dimensions explicitly so the
                // disabled legacy Graphic can no longer draw duplicate glyphs.
                layout=Title.GetComponent<LayoutElement>();
                if(layout==null)layout=Title.gameObject.AddComponent<LayoutElement>();
                layout.layoutPriority=10;
                layout.flexibleWidth=0;
                layout.flexibleHeight=0;
                // The old fitter and root layout used different width metrics.
                // Fix the child rect directly, and let only the native parent
                // layout position the background and optional info button.
                var fitter=Title.GetComponent<ContentSizeFitter>();
                if(fitter!=null)fitter.enabled=false;
                Title.enabled=false;
                Plugin.Log.LogInfo("Ingredient overlay font: "+font.name);
            }
            return true;
        }

        internal void SetLabel(string value)
        {
            if(label==null)return;
            if(current!=value)
            {
                current=value;
                label.text=value;
                Title.text=value;
                label.enableAutoSizing=false;
                label.fontSize=originalSize;
                Vector2 preferred=label.GetPreferredValues(value,100000f,100000f);
                float width=Mathf.Max(1f,Mathf.Ceil(preferred.x));
                float height=originalSize;
                layout.minWidth=layout.preferredWidth=width;
                layout.minHeight=layout.preferredHeight=height;
                Title.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,width);
                Title.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height);
            }
            // Commit the child and root dimensions in the same frame, even
            // when two hover events occur before Unity's normal layout pass.
            LayoutRebuilder.ForceRebuildLayoutImmediate(root);
            KeepOnScreen();
        }
        private void LateUpdate()
        {
            KeepOnScreen();
        }
        private void KeepOnScreen()
        {
            if(Title==null||root==null||!Title.gameObject.activeInHierarchy)return;
            var canvas=label!=null?label.canvas:Title.canvas;
            if(canvas==null)return;
            var cam=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:(canvas.worldCamera!=null?canvas.worldCamera:Camera.main);
            if(canvas.renderMode!=RenderMode.ScreenSpaceOverlay&&cam==null)return;
            var viewport=cam==null?new Rect(0,0,Screen.width,Screen.height):cam.pixelRect;
            root.GetWorldCorners(corners);
            Vector2 min=RectTransformUtility.WorldToScreenPoint(cam,corners[0]),max=min;
            for(int i=1;i<4;i++)
            {
                Vector2 p=RectTransformUtility.WorldToScreenPoint(cam,corners[i]);
                min=Vector2.Min(min,p);max=Vector2.Max(max,p);
            }
            float margin=Mathf.Max(12f,viewport.height*.045f);
            float dx=Mathf.Max(0,viewport.xMin+margin-min.x)-Mathf.Max(0,max.x-viewport.xMax+margin);
            float dy=Mathf.Max(0,viewport.yMin+margin-min.y)-Mathf.Max(0,max.y-viewport.yMax+margin);
            if(Mathf.Abs(dx)<.1f&&Mathf.Abs(dy)<.1f)return;
            if(cam==null) transform.position+=new Vector3(dx,dy,0);
            else
            {
                Vector3 p=cam.WorldToScreenPoint(transform.position);
                transform.position=cam.ScreenToWorldPoint(p+new Vector3(dx,dy,0));
            }
        }
    }

    [HarmonyPatch(typeof(IngredientTextHelper),"GetIngredientPromptTitle")]
    internal static class IngredientTitlePatch
    {
        private static void Postfix(ref string __result) { __result=IngredientLabels.Translate(__result); }
    }

    [HarmonyPatch(typeof(IngredientTextHelper),"GetIngredientPromptDesc")]
    internal static class IngredientDescriptionPatch
    {
        private static void Postfix(ref string __result) { __result=IngredientLabels.Translate(__result); }
    }
}
