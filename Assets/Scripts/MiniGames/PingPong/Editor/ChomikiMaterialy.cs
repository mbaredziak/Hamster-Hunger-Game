using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class ChomikiMaterialy
{
    const string Folder = "Assets/Materials/PingPong";

    // Tylko modele ping-ponga, żeby nie ruszać modeli z innych minigier
    static readonly string[] FolderyModeli =
    {
        "Assets/Art/Models/Characters/PingPong",
        "Assets/Art/Models/Environment/PingPong",
        "Assets/Art/Models/Props/PingPong",
    };

    class Def
    {
        public Color kolor = Color.white;
        public string tekstura;
        public float gladkosc = 0.4f;
        public float metal = 0f;
        public bool przezroczysty;
        public Vector2 kafelki = Vector2.one;
    }

    static Def D(float r, float g, float b, float gl = 0.4f, float me = 0f, float a = 1f, string tex = null)
    {
        return new Def { kolor = new Color(r, g, b, a), gladkosc = gl, metal = me, przezroczysty = a < 1f, tekstura = tex };
    }

    static Dictionary<string, Def> Definicje()
    {
        var d = new Dictionary<string, Def>
        {
            { "Kasztan_material", D(1, 1, 1, 0.7f, tex: "kasztan_kolor") },
            { "Marchewka_przekroj", D(1, 1, 1, 0.55f, tex: "marchewka_przekroj") },
            { "Marchewka_raczka", D(1, 1, 1, 0.5f, tex: "marchewka_raczka") },
            { "Stol_blat", D(0.152f, 0.381f, 0.272f, 0.5f) },
            { "Stol_linie", D(0.95f, 0.95f, 0.95f, 0.4f) },
            { "Stol_tasma", D(0.95f, 0.95f, 0.95f, 0.3f) },
            { "Stol_nogi", D(0.25f, 0.25f, 0.26f, 0.6f, 0.8f) },
            { "Stol_siatka", D(0.08f, 0.08f, 0.08f, 0.2f) },
            { "Klatka_plastik", D(0.08f, 0.08f, 0.08f, 0.7f) },
            { "Klatka_kuweta", D(0.08f, 0.08f, 0.08f, 0.7f) },
            { "Klatka_prety", D(0.11f, 0.11f, 0.11f, 0.5f, 0.6f) },
            { "Rurka", D(0.93f, 0.96f, 1f, 0.95f, a: 0.3f) },
            { "Rurka_zebra", D(0.95f, 0.97f, 1f, 0.9f, a: 0.5f) },
            { "Pierscien_0", D(0.955f, 0.584f, 0.221f, 0.5f) },
            { "Pierscien_1", D(0.978f, 0.881f, 0.313f, 0.5f) },
            { "Pierscien_2", D(0.424f, 0.827f, 0.701f, 0.5f) },
            { "Pierscien_3", D(0.931f, 0.537f, 0.701f, 0.5f) },
            { "Pierscien_4", D(0.424f, 0.665f, 0.931f, 0.5f) },
            { "Kolowrotek", D(0.906f, 0.584f, 0.248f, 0.55f) },
            { "Domek_sciany", D(0.626f, 0.881f, 0.798f, 0.4f) },
            { "Domek_dach", D(0.313f, 0.313f, 0.332f, 0.3f) },
            { "Sianko", D(0.896f, 0.809f, 0.547f, 0.2f) },
            { "Sianko_podklad", D(1, 1, 1, 0.15f, tex: "siano") },
        };
        d["Sianko_podklad"].kafelki = new Vector2(8, 5);
        return d;
    }

    [MenuItem("Chomiki/Utworz i przypisz materialy")]
    static void Uruchom()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets/Materials", "PingPong");

        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        bool urp = sh != null;
        if (!urp) sh = Shader.Find("Standard");

        var gotowe = new Dictionary<string, Material>();
        foreach (var kv in Definicje())
        {
            string sciezka = Folder + "/" + kv.Key + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(sciezka);
            if (m == null)
            {
                m = new Material(sh);
                AssetDatabase.CreateAsset(m, sciezka);
            }
            m.shader = sh;
            Ustaw(m, kv.Value, urp);
            EditorUtility.SetDirty(m);
            gotowe[kv.Key] = m;
        }
        AssetDatabase.SaveAssets();

        int modele = 0, przypisane = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Model", FolderyModeli))
        {
            string sciezka = AssetDatabase.GUIDToAssetPath(guid);
            var imp = AssetImporter.GetAtPath(sciezka) as ModelImporter;
            if (imp == null) continue;

            var nazwy = new HashSet<string>();
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(sciezka))
                if (o is Material) nazwy.Add(o.name);
            foreach (var kv in imp.GetExternalObjectMap())
                if (kv.Key.type == typeof(Material)) nazwy.Add(kv.Key.name);

            bool zmiana = false;
            foreach (string n in nazwy)
            {
                string baza = Regex.Replace(n, @"\.\d{3}$", "");
                if (gotowe.TryGetValue(baza, out var mat))
                {
                    imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), n), mat);
                    zmiana = true;
                    przypisane++;
                }
            }
            if (zmiana)
            {
                imp.SaveAndReimport();
                modele++;
            }
        }
        Debug.Log("Chomiki: utworzono " + gotowe.Count + " materialow, przypisano " + przypisane + " w " + modele + " modelach.");
    }

    static Texture2D Znajdz(string nazwa)
    {
        if (string.IsNullOrEmpty(nazwa)) return null;
        foreach (string guid in AssetDatabase.FindAssets(nazwa + " t:Texture2D"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(p) == nazwa)
                return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        }
        Debug.LogWarning("Chomiki: nie znaleziono tekstury " + nazwa + " w projekcie.");
        return null;
    }

    static void F(Material m, string p, float v)
    {
        if (m.HasProperty(p)) m.SetFloat(p, v);
    }

    static void Ustaw(Material m, Def d, bool urp)
    {
        var tex = Znajdz(d.tekstura);
        if (urp)
        {
            m.SetColor("_BaseColor", d.kolor);
            if (tex != null)
            {
                m.SetTexture("_BaseMap", tex);
                m.SetTextureScale("_BaseMap", d.kafelki);
            }
            F(m, "_Smoothness", d.gladkosc);
            F(m, "_Metallic", d.metal);
            if (d.przezroczysty)
            {
                F(m, "_Surface", 1);
                F(m, "_Blend", 0);
                F(m, "_Cull", 0);
                F(m, "_SrcBlend", (float)BlendMode.SrcAlpha);
                F(m, "_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                F(m, "_SrcBlendAlpha", (float)BlendMode.One);
                F(m, "_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
                F(m, "_ZWrite", 0);
                m.SetOverrideTag("RenderType", "Transparent");
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = (int)RenderQueue.Transparent;
            }
        }
        else
        {
            m.color = d.kolor;
            if (tex != null)
            {
                m.mainTexture = tex;
                m.mainTextureScale = d.kafelki;
            }
            F(m, "_Glossiness", d.gladkosc);
            F(m, "_Metallic", d.metal);
            if (d.przezroczysty)
            {
                F(m, "_Mode", 2);
                F(m, "_SrcBlend", (float)BlendMode.SrcAlpha);
                F(m, "_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                F(m, "_ZWrite", 0);
                m.DisableKeyword("_ALPHATEST_ON");
                m.EnableKeyword("_ALPHABLEND_ON");
                m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                m.SetOverrideTag("RenderType", "Transparent");
                m.renderQueue = (int)RenderQueue.Transparent;
            }
        }
    }
}
