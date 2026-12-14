using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TMPro;
using UnityEngine;
using VenbaYarnExtra.Scripts.Views;

namespace RTLC.Venba.RussianTranslate
{
    internal static class DialogueLayout
    {
        private sealed class PositionState
        {
            public PositionState() { }
            internal RectTransform Rect;
            internal Vector3 Base, Applied;
            internal bool HasPosition;
        }
        private static readonly ConditionalWeakTable<YarnDialogueDisplay, PositionState> Positions = new ConditionalWeakTable<YarnDialogueDisplay, PositionState>();
        private static readonly FieldInfo Container = AccessTools.Field(typeof(YarnDialogueDisplay), "containerRect");
        private static readonly FieldInfo CameraField = AccessTools.Field(typeof(YarnDialogueDisplay), "mainCamera");
        private static readonly FieldInfo LineText = AccessTools.Field(typeof(YarnDialogueDisplay), "lineText");
        private static readonly Vector3[] Corners = new Vector3[4];

        internal static bool IsDialogue(TMP_Text text)
        {
            return FindView(text) != null;
        }

        private static YarnDialogueDisplay FindView(TMP_Text text)
        {
            if (text == null) return null;
            for (Transform t = text.transform; t != null; t = t.parent)
            {
                var view = t.GetComponent<YarnDialogueDisplay>();
                if (view != null) return view;
            }
            return null;
        }

        internal static void Prepare(TMP_Text text)
        {
            if (text == null) return;
            CyrillicFont.EnsureAsset(text.font);
            text.enableWordWrapping = true;
            // The game's bubble sizes itself from preferred dimensions, so do not
            // apply the fixed-width menu's auto-sizing strategy to dialogue.
            text.enableAutoSizing = false;
            text.overflowMode = TextOverflowModes.Overflow;
        }

        internal static bool TryMeasureLine(TextMeshProUGUI label, string value, float maxWidth,
                                            float minWidth, out Vector2 size)
        {
            size = Vector2.zero;
            var view = FindView(label);
            if (view == null) return false;
            Prepare(label);
            // Choices use the same extension, but have their own layout and selection tween.
            if (LineText == null || (LineText.GetValue(view) as TMP_Text) != label ||
                !CyrillicFont.ContainsCyrillic(value) || maxWidth <= 0f || minWidth > maxWidth)
                return false;

            var natural = label.GetPreferredValues(value);
            if (natural.x <= 0f || natural.y <= 0f) return false;
            label.alignment = TextAlignmentOptions.Center;

            // Standard bubbles are 6.3 or 7 units. Keep the 4.35/4.7/5-unit
            // variants constrained. Cap the physical span in magnified scenes.
            float scale = Mathf.Max(1f, Mathf.Abs(view.transform.lossyScale.x) / 1.5f);
            float limit = maxWidth < 6.29f ? maxWidth : Mathf.Max(maxWidth, 8.5f / scale);
            const float slack = 0.04f; // TMP rounds preferred sizes to hundredths.
            float width;
            if (natural.x + slack <= limit)
            {
                width = Mathf.Max(minWidth, natural.x + slack);
            }
            else
            {
                // Use the real rendered width, including rich text and fallback glyphs.
                // Only let tall paragraphs grow wider; don't turn every bubble into a strip.
                float cap = maxWidth;
                float height = label.GetPreferredValues(value, cap, 0f).y;
                if (height > 3.35f * natural.y && limit > cap)
                {
                    cap = Mathf.Min(limit, maxWidth * 1.2f);
                    height = label.GetPreferredValues(value, cap, 0f).y;
                }
                // Balance the rows by finding the smallest width with the same height.
                // Never insert line breaks: Yarn animates indexed character ranges.
                float low = Mathf.Max(minWidth, Mathf.Min(maxWidth, 5.04f));
                float high = cap;
                for (int i = 0; i < 6 && high - low > slack; i++)
                {
                    float mid = (low + high) * 0.5f;
                    if (label.GetPreferredValues(value, mid, 0f).y <= height + 0.01f)
                        high = mid;
                    else
                        low = mid;
                }
                width = Mathf.Min(cap, high + slack);
            }
            size = new Vector2(width, label.GetPreferredValues(value, width, 0f).y);
            return size.y > 0f;
        }

        internal static void KeepOnScreen(YarnDialogueDisplay view)
        {
            var rect = Container.GetValue(view) as RectTransform;
            var cam = CameraField.GetValue(view) as Camera;
            if (rect == null || cam == null || !rect.gameObject.activeInHierarchy || rect.rect.width <= 0 || rect.rect.height <= 0) return;
            var state = Positions.GetOrCreateValue(view);
            if (state.Rect != rect || !state.HasPosition || (rect.localPosition - state.Applied).sqrMagnitude > 0.000001f)
            {
                state.Rect = rect;
                state.Base = rect.localPosition;
                state.HasPosition = true;
            }
            rect.localPosition = state.Base;
            Rect viewport = cam.pixelRect;
            float margin = Mathf.Max(8f, viewport.height * 0.025f);
            Bounds bounds = ScreenBounds(rect, cam);
            float factor = Mathf.Min(1f, (viewport.width - 2*margin) / Mathf.Max(1f,bounds.size.x), (viewport.height - 2*margin) / Mathf.Max(1f,bounds.size.y));
            // The original Update restores the original scale each frame, so
            // this constraint never accumulates or shrinks subsequent short lines.
            if (factor < 1f)
            {
                rect.localScale *= factor;
                bounds = ScreenBounds(rect,cam);
            }
            float dx = Mathf.Max(0, viewport.xMin+margin-bounds.min.x) - Mathf.Max(0,bounds.max.x-viewport.xMax+margin);
            float dy = Mathf.Max(0, viewport.yMin+margin-bounds.min.y) - Mathf.Max(0,bounds.max.y-viewport.yMax+margin);
            if (Mathf.Abs(dx) > .1f || Mathf.Abs(dy) > .1f)
            {
                Vector3 p = cam.WorldToScreenPoint(rect.position);
                rect.position = cam.ScreenToWorldPoint(p + new Vector3(dx,dy,0));
            }
            state.Applied = rect.localPosition;
        }

        private static Bounds ScreenBounds(RectTransform rect, Camera cam)
        {
            rect.GetWorldCorners(Corners);
            var b = new Bounds(cam.WorldToScreenPoint(Corners[0]),Vector3.zero);
            for(int i=1;i<4;i++) b.Encapsulate(cam.WorldToScreenPoint(Corners[i]));
            return b;
        }
    }

    [HarmonyPatch]
    internal static class DialogueMeasurementPatch
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(AccessTools.TypeByName("TextMeshProExtensions"),"GetPreferredDimensions",new[]{typeof(TextMeshProUGUI),typeof(string),typeof(float),typeof(float)});
        }

        private static bool Prefix(TextMeshProUGUI __0, string __1, float __2, float __3, ref Vector2 __result)
        {
            Vector2 size;
            if (!DialogueLayout.TryMeasureLine(__0, __1, __2, __3, out size)) return true;
            __result = size;
            return false;
        }
    }

    [HarmonyPatch(typeof(YarnDialogueDisplay),"Update")]
    internal static class DialogueViewportPatch
    {
        private static void Postfix(YarnDialogueDisplay __instance)
        {
            if (Application.isPlaying) DialogueLayout.KeepOnScreen(__instance);
        }
    }
}
