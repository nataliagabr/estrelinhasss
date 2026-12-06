
using UnityEngine;
using UnityEditor;

public class CriarMateriaisGalaxia
{
    const string pasta = "Assets/GalaxiaMateriais";

    [MenuItem("Galaxia Roxa/Criar materiais luminosos")]
    static void Criar()
    {
        if (!AssetDatabase.IsValidFolder(pasta))
            AssetDatabase.CreateFolder("Assets", "GalaxiaMateriais");

        Texture2D gas = CriarTextura(
            "TEX_Gas",
            128,
            (r2) => Mathf.Exp(-4.8f * r2)
                * Mathf.Clamp01((1f - r2) * 3f));

        Texture2D estrela = CriarTextura(
            "TEX_Estrela",
            64,
            (r2) => Mathf.Exp(-13f * r2)
                * Mathf.Clamp01((1f - r2) * 4f));

        Texture2D halo = CriarTextura(
            "TEX_Estrela_Halo",
            128,
            (r2) => (
                0.72f * Mathf.Exp(-45f * r2)
                + 0.28f * Mathf.Exp(-5.2f * r2))
                * Mathf.Clamp01((1f - r2) * 3f));

        Texture2D poeira = CriarTextura(
            "TEX_Poeira",
            128,
            (r2) => Mathf.Exp(-3.5f * r2)
                * Mathf.Clamp01((1f - r2) * 2.5f));

        CriarMaterial("MAT_Gas_Azul", gas, true);
        CriarMaterial("MAT_Estrela", estrela, true);
        CriarMaterial("MAT_Estrela_Halo", halo, true);
        CriarMaterial("MAT_Poeira", poeira, false);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Materiais e texturas da galaxia criados!");
    }

    static Texture2D CriarTextura(
        string nome,
        int tamanho,
        System.Func<float, float> formula)
    {
        string caminho = pasta + "/" + nome + ".asset";

        Texture2D textura =
            AssetDatabase.LoadAssetAtPath<Texture2D>(caminho);

        if (textura == null)
        {
            textura = new Texture2D(
                tamanho,
                tamanho,
                TextureFormat.RGBA32,
                false);

            textura.name = nome;
            textura.filterMode = FilterMode.Bilinear;
            textura.wrapMode = TextureWrapMode.Clamp;

            AssetDatabase.CreateAsset(textura, caminho);
        }

        Color[] pixels = new Color[tamanho * tamanho];

        for (int y = 0; y < tamanho; y++)
        {
            for (int x = 0; x < tamanho; x++)
            {
                float u = (x / (float)(tamanho - 1)) * 2f - 1f;
                float v = (y / (float)(tamanho - 1)) * 2f - 1f;

                float r2 = u * u + v * v;
                float alpha = r2 > 1f ? 0f : formula(r2);

                int indice = y * tamanho + x;
                pixels[indice] = new Color(1f, 1f, 1f, alpha);
            }
        }

        textura.SetPixels(pixels);
        textura.Apply();

        EditorUtility.SetDirty(textura);
        return textura;
    }

    static void CriarMaterial(
        string nome,
        Texture2D textura,
        bool aditivo)
    {
        string caminho = pasta + "/" + nome + ".mat";

        Material material =
            AssetDatabase.LoadAssetAtPath<Material>(caminho);

        Shader shader = Shader.Find(
            aditivo
            ? "Particles/Additive"
            : "Particles/Alpha Blended");

        if (shader == null)
        {
            shader = Shader.Find(
                aditivo
                ? "Legacy Shaders/Particles/Additive"
                : "Legacy Shaders/Particles/Alpha Blended");
        }

        if (shader == null)
        {
            Debug.LogError("Shader de particulas nao encontrado.");
            return;
        }

        if (material == null)
        {
            material = new Material(shader);
            material.name = nome;
            AssetDatabase.CreateAsset(material, caminho);
        }
        else
        {
            material.shader = shader;
        }

        if (material.HasProperty("_MainTex"))
            material.SetTexture("_MainTex", textura);

        if (material.HasProperty("_Color"))
            material.SetColor("_Color", Color.white);

        EditorUtility.SetDirty(material);
    }
}
