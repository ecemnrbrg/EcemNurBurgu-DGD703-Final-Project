using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// Menu: Peel Party > Use Game Fonts
/// Makes the TextMeshPro font assets from the font files in Assets/Fonts and puts them
/// on every text in the game scenes. Titles get Sniglet with a dark outline and a shadow,
/// all the other texts (buttons, labels) get Nunito.
/// </summary>
public static class GameFontSetup
{
    private const string FontFolder = "Assets/Fonts";
    private const string TitleFontFile = FontFolder + "/Sniglet_ExtraBold.ttf";
    private const string TextFontFile = FontFolder + "/Nunito_Black.ttf";
    private const string TitleFontAssetPath = FontFolder + "/Sniglet_ExtraBold_SDF.asset";
    private const string TextFontAssetPath = FontFolder + "/Nunito_Black_SDF.asset";
    private const string TitleMaterialPath = FontFolder + "/Sniglet_ExtraBold_SDF_Title.mat";
    private const string Characters =
        " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~";

    private static readonly HashSet<string> TitleNames = new HashSet<string>
    {
        "GameTitle", "SplashTitle", "SettingsTitle", "LevelSelectTitle"
    };

    private static readonly Color Ink = new Color32(43, 37, 80, 255);
    private static readonly Color Cream = new Color32(255, 247, 236, 255);
    private static readonly Color Lavender = new Color32(157, 140, 255, 255);

    [MenuItem("Peel Party/Use Game Fonts")]
    public static void UseGameFonts()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        TMP_FontAsset titleFont = GetOrCreateFontAsset(TitleFontFile, TitleFontAssetPath, 72, 12);
        TMP_FontAsset textFont = GetOrCreateFontAsset(TextFontFile, TextFontAssetPath, 72, 8);
        if (titleFont == null || textFont == null)
        {
            return;
        }
        Material titleMaterial = GetOrCreateTitleMaterial(titleFont);

        string startScene = SceneManager.GetActiveScene().path;
        int changed = 0;
        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            Scene scene = EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Single);
            List<TMP_Text> texts = new List<TMP_Text>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                texts.AddRange(root.GetComponentsInChildren<TMP_Text>(true)); // true = inactive objects too
            }
            foreach (TMP_Text text in texts)
            {
                Undo.RecordObject(text, "Use game fonts");
                if (TitleNames.Contains(text.gameObject.name))
                {
                    text.font = titleFont;
                    text.fontSharedMaterial = titleMaterial;
                    StyleTitle(text);
                }
                else
                {
                    text.font = textFont;
                }
                text.fontStyle &= ~FontStyles.Bold; // the fonts are already thick
                EditorUtility.SetDirty(text);
                changed++;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        if (!string.IsNullOrEmpty(startScene))
        {
            EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);
        }
        Debug.Log("Peel Party: the game fonts are on " + changed + " texts.");
    }

    private static void StyleTitle(TMP_Text text)
    {
        switch (text.gameObject.name)
        {
            case "GameTitle":
            case "SplashTitle":
                text.text = "<color=#FF7AA8>PEEL</color> <color=#9D8CFF>PARTY</color>";
                break;
            case "SettingsTitle":
                text.color = Cream;
                break;
            case "LevelSelectTitle":
                text.color = Lavender;
                break;
        }
    }

    private static TMP_FontAsset GetOrCreateFontAsset(string fontPath, string assetPath, int pointSize, int padding)
    {
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (fontAsset != null)
        {
            return fontAsset;
        }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        if (font == null)
        {
            Debug.LogError("Peel Party: font file not found: " + fontPath);
            return null;
        }

        fontAsset = TMP_FontAsset.CreateFontAsset(font, pointSize, padding, GlyphRenderMode.SDFAA, 1024, 1024);
        fontAsset.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
        AssetDatabase.CreateAsset(fontAsset, assetPath);

        fontAsset.material.name = fontAsset.name + " Material";
        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);

        // Put all the normal letters, numbers and signs into the font atlas now
        fontAsset.TryAddCharacters(Characters);
        foreach (Texture2D atlas in fontAsset.atlasTextures)
        {
            if (atlas != null && !AssetDatabase.Contains(atlas))
            {
                atlas.name = fontAsset.name + " Atlas";
                AssetDatabase.AddObjectToAsset(atlas, fontAsset);
            }
        }

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
        return fontAsset;
    }

    private static Material GetOrCreateTitleMaterial(TMP_FontAsset titleFont)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(TitleMaterialPath);
        if (material != null)
        {
            return material;
        }

        // Same font atlas, plus a dark outline and a shadow under the letters
        material = new Material(titleFont.material);
        material.SetFloat("_FaceDilate", 0.2f);
        material.SetColor("_OutlineColor", Ink);
        material.SetFloat("_OutlineWidth", 0.25f);
        material.EnableKeyword("OUTLINE_ON");
        material.SetColor("_UnderlayColor", Ink);
        material.SetFloat("_UnderlayOffsetX", 0f);
        material.SetFloat("_UnderlayOffsetY", -0.6f);
        material.SetFloat("_UnderlayDilate", 0.25f);
        material.SetFloat("_UnderlaySoftness", 0f);
        material.EnableKeyword("UNDERLAY_ON");
        AssetDatabase.CreateAsset(material, TitleMaterialPath);
        AssetDatabase.SaveAssets();
        return material;
    }
}
