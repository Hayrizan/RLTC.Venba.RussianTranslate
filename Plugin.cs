using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn;
using Yarn.Unity;

namespace RTLC.Venba.RussianTranslate
{
    [BepInPlugin(Id, "Venba Russian Translation (RTLC)", "1.7.5")]
    [BepInProcess("Venba.exe")]
    public sealed class Plugin : BaseUnityPlugin
    {
        internal const string Id = "rtlc.venba.russiantranslate";
        internal static readonly Dictionary<string, string> Dialogue =
            new Dictionary<string, string>(StringComparer.Ordinal);
        internal static readonly Dictionary<string, string> Terms =
            new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> Labels =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, string> NormalizedLabels =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        internal static readonly Dictionary<string, string> RadioTitles =
            new Dictionary<string, string>(StringComparer.Ordinal);
        internal static readonly Dictionary<string, string> RecipeTitles =
            new Dictionary<string, string>(StringComparer.Ordinal);
        internal static ManualLogSource Log;

        internal static void TranslateTitle(Dictionary<string, string> dictionary, ref string title)
        {
            string translated;
            if (title != null && dictionary.TryGetValue(title, out translated))
                title = translated;
        }
        private Harmony patches;
        internal static int DialogueHits;
        internal static int LabelHits;
        internal static int DialogueMisses;
        private static float nextScan;
        private static bool initialized;
        private static bool firstScan;

        private void Awake()
        {
            Log = Logger;
            if (!Config.Bind("General", "Enabled", true, "Включить русский перевод при запуске.").Value)
                return;

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Russian.xml"))
            {
                if (stream == null)
                    throw new InvalidDataException("В сборке отсутствует Russian.xml.");
                var xml = new XmlDocument();
                xml.XmlResolver = null;
                xml.Load(stream);
                foreach (XmlNode node in xml.DocumentElement.ChildNodes)
                {
                    var entry = node as XmlElement;
                    if (entry == null) continue;
                    string key = entry.GetAttribute("key");
                    if (entry.Name == "line")
                        Dialogue.Add(key, entry.InnerText);
                    else if (entry.Name == "term")
                        Terms.Add(key, entry.InnerText);
                    else if (entry.Name == "radio")
                        RadioTitles.Add(key, entry.InnerText);
                    else if (entry.Name == "recipe")
                        RecipeTitles.Add(key, entry.InnerText);
                    else if (entry.Name == "ui")
                    {
                        Labels.Add(key, entry.InnerText);
                        NormalizedLabels[Normalize(key)] = entry.InnerText;
                    }
                }
            }

            patches = new Harmony(Id);
            patches.PatchAll(typeof(Plugin).Assembly);
            initialized = true;
            // Static engine events remain subscribed even if the host object is removed by a scene bootstrap.
            SceneManager.sceneLoaded += OnSceneLoaded;
            Canvas.willRenderCanvases += Scan;
            Application.onBeforeRender += Scan;
            var host = new GameObject("RTLC Venba Localization");
            host.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(host);
            host.AddComponent<LocalizationRunner>();
            Logger.LogInfo(string.Format("Translation loaded. Yarn: {0}, I2: {1}, UI: {2}.",
                Dialogue.Count, Terms.Count, Labels.Count));
            Logger.LogInfo("Embedded translated sprites: " + SpriteTranslations.Count);
            Logger.LogInfo("Harmony targets: " + new List<MethodBase>(patches.GetPatchedMethods()).Count);
        }

        internal static bool TryGetLabel(string original, out string translation)
        {
            translation = null;
            if (string.IsNullOrEmpty(original)) return false;
            string key = original.Replace("\r\n", "\n").Trim();
            if (!Labels.TryGetValue(key, out translation) && !NormalizedLabels.TryGetValue(Normalize(key), out translation)) return false;
            if (key.Length > 1 && key == key.ToUpperInvariant()) translation = translation.ToUpperInvariant();
            return true;
        }

        private static string Normalize(string value)
        {
            return System.Text.RegularExpressions.Regex.Replace(value, @"\s+", " ").Trim();
        }

        private void OnDestroy()
        {
            // The translation belongs to the game session, not to the BepInEx manager's lifetime.
            if (initialized) Logger.LogInfo("Plugin host destroyed; static localization callbacks retained.");
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            nextScan = 0;
            Log.LogInfo("Scene loaded: " + scene.name);
            Scan();
        }

        internal static void Scan()
        {
            if (!initialized || Time.realtimeSinceStartup < nextScan) return;
            nextScan = Time.realtimeSinceStartup + 0.35f;
            try
            {
                foreach (Yarn.Unity.Localization loc in Resources.FindObjectsOfTypeAll<Yarn.Unity.Localization>())
                    YarnTables.Apply(loc);
                CyrillicFont.EnsureAll();
                SpriteTranslations.Scan();
                var elements = Resources.FindObjectsOfTypeAll<TMP_Text>();
                if (!firstScan)
                {
                    firstScan = true;
                    Log.LogInfo("Runtime scan: TMP objects=" + elements.Length);
                }
                foreach (TMP_Text element in elements)
                {
                    if (element != null && element.gameObject.scene.IsValid()) TextReplacement.Apply(element);
                }
                foreach (UnityEngine.UI.Text element in Resources.FindObjectsOfTypeAll<UnityEngine.UI.Text>())
                {
                    if (element == null || !element.gameObject.scene.IsValid()) continue;
                    string translation;
                    if (TryGetLabel(element.text, out translation) && translation != element.text)
                    {
                        element.text = translation;
                        LabelHits++;
                    }
                }
            }
            catch (Exception ex) { Log.LogError("Runtime localization scan: " + ex); }
        }
    }

    public sealed class LocalizationRunner : MonoBehaviour
    {
        private void Awake() { Plugin.Log.LogInfo("Localization runner initialized."); }
        private void LateUpdate() { Plugin.Scan(); SpriteTranslations.RefreshAnimated(); }
    }

    [HarmonyPatch(typeof(MainMenu.RecipeBook.RecipeBookTableOfContentsItem), "Setup")]
    internal static class RecipeTitlePatch
    {
        private static void Prefix(ref string __3)
        {
            Plugin.TranslateTitle(Plugin.RecipeTitles, ref __3);
        }
    }

    // The yellow return tab is independent of the numbered recipe titles.
    // Venba refreshes its controller glyph on setup, page turns and input changes.
    [HarmonyPatch(typeof(MainMenu.RecipeBook.RecipeBookTableOfContentsTabController), "DisplayControllerInteractionAllowance")]
    internal static class RecipeListTabPatch
    {
        private static void Postfix(MainMenu.RecipeBook.RecipeBookTableOfContentsTabController __instance, bool __0)
        {
            var child = __instance.transform.Find("TabImage/Text");
            var label = child == null ? null : child.GetComponent<TMP_Text>();
            string title;
            if (label == null || !Plugin.TryGetLabel("Recipe List", out title)) return;
            int space = title.IndexOf(' ');
            if (space <= 0 || space != title.LastIndexOf(' ')) return;

            // Text fills a 4 x 4 tab. Keep two explicit lines above the gamepad
            // glyph when it is visible; otherwise center them on the entire tab.
            label.alignment = TextAlignmentOptions.Center;
            label.margin = new Vector4(0.5f, 0.3f, 0.5f, __0 ? 1.85f : 0.3f);
            label.enableWordWrapping = false;
            label.fontSizeMin = 0.45f;
            label.fontSizeMax = 0.65f;
            label.enableAutoSizing = true;
            label.text = title.Replace(' ', '\n');
        }
    }

    [HarmonyPatch]
    internal static class RadioTitlePatch
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(AccessTools.TypeByName("MainMenu.Radio.RadioSongItem"), "Init");
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            FieldInfo title = AccessTools.Field(AccessTools.TypeByName("MainMenu.Radio.RadioSongEntry"), "Title");
            MethodInfo translate = AccessTools.Method(typeof(RadioTitlePatch), "Translate");
            int matches = 0;
            foreach (CodeInstruction instruction in instructions)
            {
                yield return instruction;
                if (instruction.opcode == System.Reflection.Emit.OpCodes.Ldfld && Equals(instruction.operand, title))
                {
                    matches++;
                    yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Call, translate);
                }
            }
            if (matches != 2)
                Plugin.Log.LogWarning("Unexpected radio title load count: " + matches);
        }

        private static string Translate(string title)
        {
            Plugin.TranslateTitle(Plugin.RadioTitles, ref title);
            return title;
        }
    }

    internal static class YarnTables
    {
        private static readonly FieldInfo RuntimeTable = AccessTools.Field(typeof(Yarn.Unity.Localization), "_runtimeStringTable");
        private static readonly Dictionary<int, Yarn.Unity.Localization> Applied = new Dictionary<int, Yarn.Unity.Localization>();

        internal static void Apply(Yarn.Unity.Localization loc)
        {
            if (loc == null || RuntimeTable == null) return;
            Yarn.Unity.Localization previous;
            if (Applied.TryGetValue(loc.GetInstanceID(), out previous) && ReferenceEquals(previous, loc)) return;
            var table = RuntimeTable.GetValue(loc) as Dictionary<string, string>;
            if (table == null) return;
            var ids = new HashSet<string>(loc.GetLineIDs());
            if (ids.Count == 0) return;
            int count = 0;
            foreach (string id in ids)
            {
                string ru;
                if (Plugin.Dialogue.TryGetValue(id, out ru)) { table[id] = ru; count++; }
            }
            Applied[loc.GetInstanceID()] = loc;
            Plugin.Log.LogInfo(string.Format("Yarn table {0} ({1}): {2}/{3} translated", loc.name, loc.LocaleCode, count, ids.Count));
        }
    }

    // Venba officially has en/fr. Use the complete English base string IDs as
    // the Russian text source, without changing audio language or save settings.
    [HarmonyPatch(typeof(Localization.VenbaLocalizationManager), "UpdateLang")]
    internal static class LanguagePatch
    {
        private static void Prefix(ref Localization.VenbaLocalizationManager.SupportedLang __0)
        {
            __0 = Localization.VenbaLocalizationManager.SupportedLang.en;
        }
    }

    [HarmonyPatch(typeof(YarnProject), "GetLocalization")]
    internal static class YarnProjectPatch
    {
        private static void Postfix(Yarn.Unity.Localization __result) { YarnTables.Apply(__result); }
    }

    [HarmonyPatch(typeof(Yarn.Unity.Localization), "GetLocalizedString")]
    internal static class DialoguePatch
    {
        private static void Postfix(string __0, ref string __result)
        {
            string translated;
            if (__0 != null && Plugin.Dialogue.TryGetValue(__0, out translated))
            {
                __result = translated;
                Plugin.DialogueHits++;
            }
        }
    }

    // Venba normally requests a complete LocalizedLine through this provider.
    [HarmonyPatch(typeof(TextLineProvider), "GetLocalizedLine")]
    internal static class YarnLinePatch
    {
        private static void Postfix(Line __0, ref LocalizedLine __result)
        {
            LineReplacement.Replace(__result, __0.ID);
        }
    }

    // The game's own dialogue gateway receives the line before parsing its actor/tag metadata.
    // This also covers non-TextLineProvider implementations and custom in-game line handlers.
    [HarmonyPatch(typeof(VenbaYarnExtra.Core.Infrastructure.YarnDialogueGateway), "RunLine")]
    internal static class DialogueGatewayPatch
    {
        private static void Prefix(LocalizedLine __0)
        {
            LineReplacement.Replace(__0, __0 == null ? null : __0.TextID);
        }
    }

    internal static class LineReplacement
    {
        internal static void Replace(LocalizedLine line, string id)
        {
            if (line == null || string.IsNullOrEmpty(id)) return;
            string translated;
            if (!Plugin.Dialogue.TryGetValue(id, out translated))
            {
                if (Plugin.DialogueMisses++ < 8)
                    Plugin.Log.LogWarning("Нет перевода Yarn: " + id);
                return;
            }
            if (line.RawText == translated) return;
            line.RawText = translated;
            Plugin.DialogueHits++;
            if (Plugin.DialogueHits <= 6)
                Plugin.Log.LogInfo("Подменена строка Yarn: " + id);
            if (CyrillicFont.ContainsCyrillic(translated)) CyrillicFont.Ensure();
        }
    }

    [HarmonyPatch(typeof(AudioLineProvider), "GetLocalizedLine")]
    internal static class AudioYarnLinePatch
    {
        private static void Postfix(Line __0, LocalizedLine __result) { LineReplacement.Replace(__result, __0.ID); }
    }

    [HarmonyPatch(typeof(VenbaYarnExtra.Core.Infrastructure.YarnDialogueGateway), "RunOptions")]
    internal static class DialogueOptionsPatch
    {
        private static void Prefix(DialogueOption[] __0)
        {
            if (__0 == null) return;
            foreach (var option in __0)
                if (option != null && option.Line != null) LineReplacement.Replace(option.Line, option.TextID);
        }
    }

    [HarmonyPatch(typeof(TermData), "GetTranslation")]
    internal static class TermPatch
    {
        private static void Postfix(TermData __instance, ref string __result)
        {
            string translated;
            if (__instance.Term != null && Plugin.Terms.TryGetValue(__instance.Term, out translated))
                __result = translated;
        }
    }

    // Serialized menu labels and labels assembled by the game both pass through TMP before layout.
    [HarmonyPatch(typeof(TMP_Text), "ParseInputText")]
    internal static class TextPatch
    {
        private static void Prefix(TMP_Text __instance)
        {
            TextReplacement.Apply(__instance);
        }
    }

    [HarmonyPatch(typeof(TMP_Text), "set_text")]
    internal static class TextSetterPatch
    {
        private static void Prefix(TMP_Text __instance, ref string __0)
        {
            if (DialogueLayout.IsDialogue(__instance)) return;
            string translated;
            if (Plugin.TryGetLabel(__0, out translated))
            {
                TextReplacement.Fit(__instance, __0, translated);
                __0 = translated;
                Plugin.LabelHits++;
                if (Plugin.LabelHits <= 6)
                    Plugin.Log.LogInfo("Подменена строка TMP через setter");
                if (CyrillicFont.ContainsCyrillic(translated)) CyrillicFont.Ensure();
            }
        }
    }

    [HarmonyPatch(typeof(TextMeshProUGUI), "OnEnable")]
    internal static class UITextEnabledPatch
    {
        private static void Postfix(TextMeshProUGUI __instance)
        {
            TextReplacement.Apply(__instance);
        }
    }

    internal static class TextReplacement
    {
        // World-space pause-label #632 in level2. Keep the native icon and input target.
        private static bool FitPauseExit(TMP_Text target, string value)
        {
            if (!(target is TextMeshPro) || target.name != "Text") return false;
            Transform display = target.transform.parent;
            Transform menu = display == null ? null : display.parent;
            Transform container = menu == null ? null : menu.parent;
            if (display == null || display.name != "ExitToDesktopDisplay" ||
                menu == null || menu.name != "PauseMenu" ||
                container == null || container.name != "PauseMenuContainer") return false;
            if (!string.Equals(value, "Выйти из игры", StringComparison.OrdinalIgnoreCase)) return false;

            var rect = target.rectTransform;
            var size = new Vector2(6.40f, 1.15f);
            var position = new Vector2(-2.40f, -1.86f);
            if (rect.sizeDelta != size) rect.sizeDelta = size;
            if (rect.anchoredPosition != position) rect.anchoredPosition = position;
            if (target.alignment != TextAlignmentOptions.Center) target.alignment = TextAlignmentOptions.Center;
            if (target.enableWordWrapping) target.enableWordWrapping = false;
            if (target.fontSizeMin != 8f) target.fontSizeMin = 8f;
            if (target.fontSizeMax != 10f) target.fontSizeMax = 10f;
            if (!target.enableAutoSizing) target.enableAutoSizing = true;
            return true;
        }


        internal static void Fit(TMP_Text target, string original, string translated)
        {
            if (target == null || DialogueLayout.IsDialogue(target)) return;
            if (FitPauseExit(target, translated) || translated.Length <= original.Length) return;
            // The credits hint sits in a bottom-right, preferred-size horizontal group.
            // Expand only this label to the left; preserve the icon and all other prompts.
            if (original == "Skip (Hold)" && target is TextMeshProUGUI && target.name == "Text")
            {
                Transform glyph = target.transform.parent;
                Transform canvas = glyph == null ? null : glyph.parent;
                Transform credits = canvas == null ? null : canvas.parent;
                if (glyph != null && glyph.name == "GlyphWithText" &&
                    canvas != null && canvas.name == "Canvas" &&
                    credits != null && credits.name == "CreditsController" && credits.parent == null &&
                    target.rectTransform.rect.width < 300f)
                    target.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 300f);
            }
            if ((original.IndexOf('\n') < 0 && translated.IndexOf('\n') < 0) || target.name == "EngText")
            {
                float size = target.fontSize;
                target.enableWordWrapping = false;
                if (!target.enableAutoSizing)
                {
                    target.fontSizeMin = size * 0.6f;
                    target.fontSizeMax = size;
                    target.enableAutoSizing = true;
                }
            }
        }

        internal static void Apply(TMP_Text target)
        {
            string current = target.text;
            FitPauseExit(target, current);
            if (string.IsNullOrEmpty(current)) return;
            if (DialogueLayout.IsDialogue(target))
            {
                if (CyrillicFont.ContainsCyrillic(current)) CyrillicFont.EnsureAsset(target.font);
                return;
            }
            string translated;
            if (Plugin.TryGetLabel(current, out translated) && translated != current)
            {
                CyrillicFont.EnsureAsset(target.font);
                Fit(target, current, translated);
                target.text = translated;
                current = translated;
                Plugin.LabelHits++;
                if (Plugin.LabelHits <= 6)
                    Plugin.Log.LogInfo("Переведён элемент интерфейса: " + target.name);
            }
            if (CyrillicFont.ContainsCyrillic(current)) CyrillicFont.EnsureAsset(target.font);
        }
    }
}
