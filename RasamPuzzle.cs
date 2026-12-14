using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TMPro;

namespace RTLC.Venba.RussianTranslate
{
    // CookingLevel_Rasam/GameCanvas/LiveRecipeStep, not Yarn dialogue.
    // These are Kavin's provisional readings: neither correct his colours and
    // "grains" nor fill in the unknown ingredients. Keep ordinary spaces for
    // GotoFakeNextStep; it masks every UTF-16 code unit except ASCII space.
    internal static class RasamRows
    {
        internal static string Translate(string value)
        {
            switch (value)
            {
                case "Toast both of the grains first.":
                    return "Сначала обжарьте оба вида зёрен.";
                case "Next add red leaves and green chillies":
                case "Next Add red leaves and green chillies":
                    return "Затем добавьте красные листья и зелёный чили.";
                case "Add minced ??? and crushed ginger garlic":
                    return "Добавьте рубленый ??? и толчёный имбирь с чесноком.";
                case "First add ??? that \"creates\" water. Then add water itself.":
                    return "Сначала добавьте ???, что «даёт» воду. Потом воду.";
                case "Add ??? and ??? to taste.":
                    return "Добавьте ??? и ??? по вкусу.";

                // Alternate serialized Paper component and initial TMP caption.
                case "Add ??? and ???. Should hear popping sound":
                    return "Добавьте ??? и ???. Они должны затрещать.";
                case "Add minced ??? and crushed ??? ":
                    return "Добавьте рубленый ??? и толчёный ???.";
                case "Ok I should something add and wait till water is \"created\". The second thing seems to be more water.":
                    return "Сперва что-то «даёт» воду. Потом, похоже, ещё вода.";
                case "It says Something about the first two things added will pop?? ":
                    return "Первые два ингредиента должны затрещать?";
                default: return value;
            }
        }

        internal static bool Apply(List<string> rows)
        {
            if (rows == null) return false;
            bool changed = false;
            for (int i = 0; i < rows.Count; i++)
            {
                string ru = Translate(rows[i]);
                if (ru == rows[i]) continue;
                rows[i] = ru;
                changed = true;
            }
            return changed;
        }
    }

    [HarmonyPatch]
    internal static class RasamPuzzlePatch
    {
        // HarmonyX runs Prepare before requesting the target methods. A changed
        // game build must skip this whole group, not interrupt PatchAll or only
        // translate one end of the mask/tween pair.
        private static MethodBase[] methods;

        private static bool Prepare()
        {
            if (methods != null) return true;
            Type t = AccessTools.TypeByName("LiveRecipeStep");
            if (t == null) return false;
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic | BindingFlags.DeclaredOnly | BindingFlags.ExactBinding;
            var rows = t.GetField("recipeStepContents", flags);
            var contents = t.GetField("recipeContents", flags);
            if (rows == null || rows.FieldType != typeof(List<string>) ||
                contents == null || contents.FieldType != typeof(TextMeshProUGUI)) return false;
            var targets = new[] {
                t.GetMethod("Show", flags, null, Type.EmptyTypes, null),
                t.GetMethod("GotoFakeNextStep", flags, null, new[] { typeof(int) }, null),
                t.GetMethod("TweenFakeStepToActualContents", flags, null, new[] { typeof(int), typeof(Action) }, null),
                t.GetMethod("UpdateContents", flags, null, new[] { typeof(int) }, null)
            };
            foreach (var target in targets)
                if (target == null || target.ReturnType != typeof(void) || target.ContainsGenericParameters)
                    return false;
            methods = targets;
            return true;
        }

        private static IEnumerable<MethodBase> TargetMethods() { return methods; }

        // Translate the instance's list BEFORE the original builds the question
        // marks. Its tween then reads a destination of exactly the masked length.
        // Leave the native 1.5 s tween, callbacks, input and step order intact.
        private static void Prefix(List<string> ___recipeStepContents, TextMeshProUGUI ___recipeContents)
        {
            if (___recipeContents == null || !RasamRows.Apply(___recipeStepContents)) return;
            CyrillicFont.EnsureAsset(___recipeContents.font);
            // 2577 x 153 native box. Fixed cap prevents size changes at random
            // intermediate reveal frames; do not resize dialogue or other TMP.
            ___recipeContents.enableWordWrapping = false;
            if (___recipeContents.fontSize > 100f) ___recipeContents.fontSize = 100f;
            string initial = ___recipeContents.text;
            string localized = RasamRows.Translate(initial);
            if (localized != initial) ___recipeContents.text = localized;
        }
    }
}
