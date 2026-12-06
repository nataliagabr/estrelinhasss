
using UnityEngine;
using UnityEditor;

public class CriarMalhaBracos
{
    [MenuItem("Galaxia Roxa/Corrigir malha dos bracos")]
    static void Criar()
    {
        const int quantidade = 12399;

        Vector3[] vertices = new Vector3[quantidade];
        int[] triangulos = new int[quantidade];

        Random.InitState(1917);

        for (int i = 0; i < quantidade; i++)
        {
            float r = Mathf.Lerp(0.7f, 5.8f,
                Mathf.Pow(Random.value, 0.9f));

            int braco = Random.value < 0.5f ? 0 : 1;
            float desvio = Random.value < 0.29f ? 1.30f : 0f;

            float angulo =
                4.85f * Mathf.Log((r + 0.65f) / 1.15f)
                + braco * Mathf.PI
                + desvio;

            float largura = 0.28f;

            angulo += Random.Range(-1f, 1f)
                * largura / Mathf.Max(0.6f, r);

            angulo += 0.085f
                * Mathf.Sin(r * 2.2f + braco);

            r = Mathf.Max(0.03f,
                r + Random.Range(-1f, 1f) * largura * 0.55f);

            float x = r * Mathf.Cos(angulo);
            float y = r * Mathf.Sin(angulo);
            float z = Random.Range(-0.08f, 0.08f);

            vertices[i] = new Vector3(x, y, z);
            triangulos[i] = i;
        }

        Mesh malha = AssetDatabase.LoadAssetAtPath<Mesh>(
            "Assets/MalhaPontosBracosAzuis.asset");

        if (malha == null)
        {
            malha = new Mesh();
            AssetDatabase.CreateAsset(
                malha,
                "Assets/MalhaPontosBracosAzuis.asset");
        }

        malha.Clear();
        malha.vertices = vertices;
        malha.triangles = triangulos;
        malha.RecalculateBounds();

        EditorUtility.SetDirty(malha);
        AssetDatabase.SaveAssets();

        Debug.Log("Malha dos braços corrigida!");
    }
}
