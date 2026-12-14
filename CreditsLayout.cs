// Generated from analysis/qa-v174-credits/CreditsLayout.template and layout.py.
// Uses the game's own freshly instantiated pages, never the serialized originals.
using System;
using System.Collections.Generic;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RTLC.Venba.RussianTranslate
{
    internal static class CreditPageLayout
    {
        private sealed class Slot
        {
            internal readonly float Y, Height, Maximum;
            internal readonly string Lines;
            internal Slot(float y, float height, float maximum, string lines = null)
            { Y = y; Height = height; Maximum = maximum; Lines = lines; }
        }

        // Stable key = serialized page name + direct TMP child. Never match by a
        // person's name or by a generic "Text (TMP)" label across the game.
        private static readonly Dictionary<string, Slot> Slots = new Dictionary<string, Slot>(StringComparer.Ordinal)
        {
            { "1RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 3.0f) }, // 545
            { "AdditionalMusicCredits_Right4/AlphaSomething", new Slot(4.2f, 1.57f, 1.25f) }, // 546
            { "AdditionalMusicCredits_Right4/Mix & Master", new Slot(1.6f, 1.57f, 1.0f) }, // 547
            { "AdditionalMusicCredits_Right4/Vocals", new Slot(-4.3f, 1.57f, 1.0f) }, // 549
            { "AdditionalMusicCredits_Right4/Lakshman", new Slot(-0.65f, 2.65f, 1.25f, "Lakshman Chandrasekaran\n@ The Dropline Studio") }, // 550
            { "AdditionalMusicCredits_Right4/Divya", new Slot(-6f, 1.57f, 1.25f) }, // 551
            { "AdditionalMusicCredits_Right4/Music & Lyrics", new Slot(6f, 1.57f, 1.0f) }, // 552
            { "1LeftPage/Text (TMP)", new Slot(0f, 12.5f, 2.37f) }, // 553
            { "AdditionalDesignPageRight/JasonRoy", new Slot(5.05f, 1.36f, 1.25f) }, // 554
            { "FoodConsultantsPageRight/Names", new Slot(0f, 12.5f, 1.25f) }, // 555
            { "RightSpecThanksPage/Daniel", new Slot(-6f, 1.88f, 1.5f) }, // 556
            { "AdditionalMusicCredits_Right2/Raasa", new Slot(6.63f, 1.31f, 1.0f) }, // 557
            { "LeftSpecThanksPage/May", new Slot(-6f, 1.88f, 1.5f) }, // 558
            { "RightPopagendaPage/Text (TMP) (6)", new Slot(-5.5f, 1.9f, 1.0f) }, // 559
            { "RightLaundryBear/Andrew", new Slot(4.2f, 1.69f, 1.25f) }, // 560
            { "8LeftPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f) }, // 561
            { "AdditionalMusicCredits_Right/KuralVenbaPeople", new Slot(4.38f, 3.02f, 0.7f) }, // 562
            { "LeftPopAgendaPage/Title", new Slot(4.9f, 3.8f, 1.01f) }, // 563
            { "9LeftPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f) }, // 564
            { "LeftSpecThanksPage/Ihor", new Slot(2f, 1.88f, 1.5f) }, // 565
            { "RightSpecThanksPage/Nathan", new Slot(4f, 1.88f, 1.5f) }, // 566
            { "RightSpecThanksPage/Jamie", new Slot(6f, 1.88f, 1.5f) }, // 567
            { "RightSpecThanksPage/Greg", new Slot(0f, 1.88f, 1.5f) }, // 568
            { "RightSpecThanksPage/Kaitlin", new Slot(2f, 1.88f, 1.5f) }, // 569
            { "AdditionalMusicCredits_Left2/TheeyePeople", new Slot(-0.64f, 3.02f, 0.7f) }, // 570
            { "AdditionalDesignPageRight/Ariana", new Slot(-6.55f, 1.36f, 1.25f) }, // 571
            { "AdditionalDesignPageRight/Recipe Design", new Slot(-1.2f, 1.36f, 1.0f) }, // 572
            { "LeftLegal/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f, "Юридическая\nподдержка") }, // 573
            { "11LeftPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f) }, // 574
            { "LeftIndrani/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f, "Маркетинг\nпосле выхода") }, // 575
            { "10LeftPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f) }, // 576
            { "5RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.28f, "Tatsuya\nMorita-Ahad") }, // 577
            { "4RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 3.0f) }, // 578
            { "RightQAPage2/Text (TMP) (1)", new Slot(0f, 12.5f, 1.59f) }, // 579
            { "RightQAPage/Text (TMP) (1)", new Slot(0f, 12.5f, 1.59f) }, // 580
            { "AdditionalMusicCredits_Right2/Outro", new Slot(1.61f, 1.31f, 1.0f) }, // 581
            { "AdditionalMusicCredits_Left3_TikTik/People2", new Slot(-6.3f, 1.99f, 0.7f) }, // 582
            { "LeftLaundryBear/Text (TMP) (1)", new Slot(4.8f, 3.8f, 1.01f) }, // 583
            { "LeftPixelles/Text (TMP) (1)", new Slot(0f, 12.5f, 2.04f, "Спасибо за щедрую\nподдержку!") }, // 584
            { "LeftOntarioCreates/Text (TMP) (1)", new Slot(0f, 12.5f, 2.04f) }, // 585
            { "10RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.14f) }, // 586
            { "RightLaundryBear/Jayme", new Slot(-6f, 1.69f, 1.25f) }, // 587
            { "8RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.38f) }, // 589
            { "9RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.14f) }, // 591
            { "AdditionalMusicCredits_Left3_TikTik/Tiktik", new Slot(6.73f, 1.19f, 1.0f) }, // 592
            { "AdditionalMusicCredits_Left2/KanniKanini", new Slot(6.63f, 1.31f, 1.0f) }, // 593
            { "RightEkaCredits/Text (TMP) (1)", new Slot(2.4f, 6.35f, 2.03f, "Chandana\nEkanayake") }, // 594
            { "RightIndrani/Text (TMP) (1)", new Slot(0f, 12.5f, 2.14f) }, // 595
            { "11RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.14f) }, // 596
            { "RightLegal/Text (TMP) (1)", new Slot(0f, 12.5f, 2.14f) }, // 597
            { "AdditionalMusicCredits_Right/ChellakuttyPeople", new Slot(-5.66f, 3.02f, 0.7f) }, // 598
            { "RightPopagendaPage/Text (TMP) (5)", new Slot(-3.3000000000000007f, 1.9f, 1.0f) }, // 599
            { "AdditionalDesignPageRight/AdditionalCharacterDesign", new Slot(6.55f, 1.36f, 1.0f) }, // 602
            { "LeftQAPage2/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f, "Руководитель\nтестирования") }, // 603
            { "LeftQAPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f, "Руководитель\nтестирования") }, // 604
            { "AdditionalMusicCredits_Right/Chellakutty", new Slot(-3.41f, 1.31f, 1.0f) }, // 605
            { "LeftEkaCredits/Text (TMP) (1)", new Slot(5.75f, 2.95f, 1.37f) }, // 606
            { "LeftSpecThanksPage/Chris", new Slot(-2f, 1.88f, 1.5f) }, // 607
            { "AdditionalMusicCredits_Right2/OutroPeople", new Slot(-0.64f, 3.02f, 0.7f) }, // 608
            { "7LeftPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f) }, // 609
            { "AdditionalMusicCredits_Left2/Theeye", new Slot(1.61f, 1.31f, 1.0f) }, // 610
            { "RightPopagendaPage/Text (TMP) (3)", new Slot(1.0999999999999996f, 1.9f, 1.0f) }, // 611
            { "3LeftPage/Text (TMP)", new Slot(0f, 12.5f, 1.69f, "Продюсирование\nи работа\nнад текстом") }, // 612
            { "2LeftPage/Text (TMP)", new Slot(0f, 12.5f, 2.37f) }, // 613
            { "2RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.31f) }, // 614
            { "RightLaundryBear/Kat", new Slot(-0.9f, 1.69f, 1.25f) }, // 616
            { "LeftVictoria/Text (TMP) (1)", new Slot(5.76f, 3.12f, 1.5f) }, // 617
            { "LeftSpecThanksPage/Max", new Slot(4f, 1.88f, 1.5f) }, // 618
            { "LeftSpecThanksPage/Regina", new Slot(-4f, 1.88f, 1.5f) }, // 619
            { "RightSpecThanksPage/Vignesh", new Slot(-2f, 1.88f, 1.5f) }, // 621
            { "AdditionalMusicCredits_Left4/Text (TMP) (1)", new Slot(0f, 12.5f, 1.8f) }, // 622
            { "AdditionalMusicCredits_Right2/GoodTime", new Slot(-3.41f, 1.31f, 1.0f) }, // 623
            { "AdditionalDesignPageRight/Divya", new Slot(-2.7f, 1.36f, 1.25f) }, // 624
            { "AdditionalMusicCredits_Right/NeedhanePeople", new Slot(-0.64f, 3.02f, 0.7f) }, // 625
            { "RightPopagendaPage/Text (TMP) (2)", new Slot(3.3f, 1.9f, 1.0f) }, // 626
            { "5LeftPage/Text (TMP)", new Slot(0f, 12.5f, 2.1f, "Ведущий\nсистемный\nпрограммист") }, // 627
            { "4LeftPage/Text (TMP)", new Slot(0f, 12.5f, 2.1f) }, // 628
            { "AdditionalMusicCredits_Right2/GoodTimePeople", new Slot(-5.66f, 3.02f, 0.7f) }, // 629
            { "RightPopagendaPage/Text (TMP) (4)", new Slot(-1.1000000000000005f, 1.9f, 1.0f) }, // 630
            { "AdditionalMusicCredits_Left/Text (TMP) (1)", new Slot(0f, 12.5f, 1.8f) }, // 631
            { "AdditionalDesignPageRight/Venba Title Design", new Slot(2.7f, 1.36f, 1.0f) }, // 632
            { "RightSpecThanksPage/Yadu", new Slot(-4f, 1.88f, 1.5f) }, // 633
            { "6LeftPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.13f) }, // 634
            { "AdditionalMusicCredits_Left3_TikTik/People", new Slot(0.52f, 10.94f, 0.7f) }, // 635
            { "AdditionalMusicCredits_Left2/KanniKaniniPeople", new Slot(4.38f, 3.02f, 0.7f) }, // 636
            { "7RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 2.38f) }, // 637
            { "LeftSpecThanksPage/Jesse", new Slot(0f, 1.88f, 1.5f) }, // 638
            { "RightVictoria/Text (TMP) (2)", new Slot(1.3f, 5.95f, 1.96f) }, // 639
            { "RightLaundryBear/AndrewTitle", new Slot(6f, 1.69f, 1.0f) }, // 640
            { "AdditionalDesignPageRight/Cecile", new Slot(1.2f, 1.36f, 1.25f) }, // 641
            { "RightLaundryBear/JaymeTitle", new Slot(-4.2f, 1.69f, 1.0f) }, // 642
            { "RightLaundryBear/KatTitle", new Slot(0.9f, 1.69f, 1.0f) }, // 643
            { "AdditionalMusicCredits_Right/Needhane", new Slot(1.61f, 1.31f, 1.0f) }, // 644
            { "LeftWholesomeGames/Text (TMP) (1)", new Slot(0f, 12.5f, 2.04f, "Особая\nблагодарность") }, // 646
            { "LeftSpecThanksPage/Text (TMP) (1)", new Slot(6.1f, 2.1f, 1.32f) }, // 647
            { "AdditionalMusicCredits_Left2/ThulludhadiValasu", new Slot(-3.41f, 1.31f, 1.0f) }, // 648
            { "AdditionalMusicCredits_Right2/RaasaPeople", new Slot(4.38f, 3.02f, 0.7f) }, // 654
            { "FoodConsultantsPageLeft/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f, "Кулинарные\nконсультанты") }, // 655
            { "AdditionalDesignPageLeft/Text (TMP) (1)", new Slot(0f, 12.5f, 2.45f) }, // 656
            { "AdditionalMusicCredits_Left2/PonniyilaPeople", new Slot(-5.66f, 3.02f, 0.7f) }, // 657
            { "AdditionalDesignPageRight/Recipe Book Support", new Slot(-5.05f, 1.36f, 1.0f) }, // 658
            { "6RightPage/Text (TMP) (1)", new Slot(0f, 12.5f, 1.8f, "Kanwarjaspreet\n(Jesse) Singh Jaura") }, // 659
            { "3RightPage/Text (TMP)", new Slot(0f, 12.5f, 2.18f) }, // 660
            { "RightPopagendaPage/Text (TMP) (1)", new Slot(5.5f, 1.9f, 1.0f) }, // 661
            { "LeftWwise/Text (TMP) (1)", new Slot(6.68f, 1.42f, 1.37f) }, // 662
            { "AdditionalMusicCredits_Right/KuralVenba", new Slot(6.63f, 1.31f, 1.0f) }, // 663
            { "RightWwise/Text (TMP) (1)", new Slot(6.0f, 2.64f, 1.37f) }, // 665
        };

        internal static void Fit(GameObject page)
        {
            if (page == null) return;
            var container = page.transform.parent;
            if (container == null || container.name != "Container") return;
            var owner = container.parent as RectTransform;
            if (owner == null || (owner.name != "LeftPageCanvas" && owner.name != "RightPageCanvas")) return;
            string section = page.name;
            if (section.EndsWith("(Clone)", StringComparison.Ordinal))
                section = section.Substring(0, section.Length - 7);
            var targets = page.GetComponentsInChildren<TextMeshProUGUI>(true);
            if (targets.Length == 0) return;
            // Do not mix an unknown future version of a prefab with known credits.
            foreach (var target in targets)
                if (target.transform.parent != page.transform || !Slots.ContainsKey(section + "/" + target.name))
                    return;

            if (section == "RightPopagendaPage")
            {
                if (targets.Length != 6) return;
                var group = page.GetComponent<VerticalLayoutGroup>();
                if (group != null) group.enabled = false;
            }
            foreach (var label in targets)
            {
                var slot = Slots[section + "/" + label.name];
                TextReplacement.Apply(label);
                if (slot.Lines != null && SameWords(label.text, slot.Lines))
                    label.text = slot.Lines;

                // Only change the child rect. Page, CanvasGroup, art, page-turn
                // animation, hold durations and the credits data remain untouched.
                var rt = label.rectTransform;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
                rt.sizeDelta = new Vector2(12f, slot.Height);
                rt.anchoredPosition = new Vector2(0f, slot.Y);
                label.margin = new Vector4(.07f, .015f, .07f, .015f);
                label.alignment = TextAlignmentOptions.Center;
                label.enableWordWrapping = false; // Preserve semantic breaks and full names.
                label.fontSizeMin = .45f;
                label.fontSizeMax = slot.Maximum;
                label.fontSize = slot.Maximum;
                label.enableAutoSizing = true;
            }
        }

        private static bool SameWords(string actual, string expected)
        {
            if (actual == null) return false;
            return string.Join(" ",actual.Split((char[])null,StringSplitOptions.RemoveEmptyEntries)) ==
                   string.Join(" ",expected.Split((char[])null,StringSplitOptions.RemoveEmptyEntries));
        }
    }

    [HarmonyPatch(typeof(global::Credits.CreditsController), "SwapToNextLeftPage")]
    internal static class CreditLeftPagePatch
    {
        private static void Postfix(GameObject ___leftPageGO) { CreditPageLayout.Fit(___leftPageGO); }
    }

    [HarmonyPatch(typeof(global::Credits.CreditsController), "SwapToNextRightPage")]
    internal static class CreditRightPagePatch
    {
        private static void Postfix(GameObject ___rightPageGO) { CreditPageLayout.Fit(___rightPageGO); }
    }

    // Only the bottom-left back glyph on the main menu's child screens.
    // The different Return to Main Menu action in the save popup is not touched.
    [HarmonyPatch(typeof(TextMeshProUGUI), "OnEnable")]
    internal static class BackToMainMenuGlyphPatch
    {
        private static void Postfix(TextMeshProUGUI __instance)
        {
            if (__instance == null || __instance.name != "Text") return;
            Transform glyph = __instance.transform.parent;
            if (glyph == null || glyph.name != "BackToMainMenuGlyph") return;
            string text = __instance.text;
            if (string.IsNullOrEmpty(text)) return;
            string phrase = text.Replace("\r", "").Replace('\n',' ').Trim();
            if (!(string.Equals(phrase,"Main Menu",StringComparison.OrdinalIgnoreCase) ||
                string.Equals(phrase,"Главное меню",StringComparison.OrdinalIgnoreCase) ||
                phrase=="МЕНЮ")) return;
            CyrillicFont.EnsureAsset(__instance.font);
            __instance.rectTransform.sizeDelta = new Vector2(140f, 100f);
            __instance.alignment = TextAlignmentOptions.Top;
            __instance.margin = Vector4.zero;
            __instance.enableWordWrapping = false;
            __instance.fontSizeMin = 29f;
            __instance.fontSizeMax = 45f;
            __instance.fontSize = 45f;
            __instance.enableAutoSizing = true;
            __instance.text = "МЕНЮ";
        }
    }
}
