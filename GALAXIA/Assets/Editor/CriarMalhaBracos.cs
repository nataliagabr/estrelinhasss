
using UnityEngine;
using UnityEditor;

public static class CriarMalhaBracos
{
    [MenuItem("Galaxia Roxa/Criar malha dos bracos")]
    public static void Criar()
    {
        const int quantidade = 12400;

        Random.InitState(881126);

        Vector3[] vertices = new Vector3[quantidade];
        int[] triangulos = new int[quantidade];

        for (int i = 0; i < quantidade; i++)
        {
            vertices[i] = PontoBraco();
            triangulos[i] = i;
        }

        Mesh malha = new Mesh();
        malha.name = "MalhaPontosBracosAzuis";
        malha.indexFormat =
            UnityEngine.Rendering.IndexFormat.UInt32;

        malha.vertices = vertices;
        malha.triangles = triangulos;
        malha.RecalculateBounds();

        AssetDatabase.CreateAsset(
            malha,
            "Assets/MalhaPontosBracosAzuis.asset"
        );

        AssetDatabase.SaveAssets();

        Debug.Log("Malha dos bracos espirais criada!");
    }

    static float U()
    {
        return Random.value;
    }

    static float G()
    {
        return Mathf.Sqrt(
            -2f * Mathf.Log(Mathf.Max(0.000001f, U()))
        ) * Mathf.Cos(2f * Mathf.PI * U());
    }

    static Vector3 PontoBraco()
    {
        float min = 0.65f;
        float max = 7.9f;
        float largura = 0.67f;
        float deslocamento = 0.04f;
        float altura = 0.10f;

        float r = Mathf.Lerp(
            min, max, Mathf.Pow(U(), 0.90f)
        );

        int arm = U() < 0.5f ? 0 : 1;
        float ramo = U() < 0.29f ? 1.30f : 0f;

        float a = 4.85f * Mathf.Log((r + 0.65f) / 1.15f)
                  + arm * Mathf.PI + ramo + deslocamento;

        a += G() * largura / Mathf.Max(0.6f, r)
             + 0.085f * Mathf.Sin(r * 2.2f + arm);

        r = Mathf.Max(0.03f, r + G() * largura * 0.55f);

        return new Vector3(
            r * Mathf.Cos(a),
            r * Mathf.Sin(a),
            G() * altura
        );
    }
}
