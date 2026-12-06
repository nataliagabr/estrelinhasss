
using UnityEngine;
using UnityEditor;

public class CriarMalhaDisco
{
    [MenuItem("Galaxia Roxa/Corrigir malha do disco")]
    static void Criar()
    {
        const int quantidade = 12399;

        Vector3[] vertices = new Vector3[quantidade];
        int[] triangulos = new int[quantidade];

        Random.InitState(1917);

        for (int i = 0; i < quantidade; i++)
        {
            float r;

            do
            {
                r = -1.6f * Mathf.Log(
                    Mathf.Max(0.00001f,
                    Random.value * Random.value));
            }
            while (r > 5.8f);

            float angulo = Random.value * Mathf.PI * 2f;

            float x = r * Mathf.Cos(angulo);
            float y = r * Mathf.Sin(angulo);
            float z = Random.Range(-0.08f, 0.08f);

            vertices[i] = new Vector3(x, y, z);
            triangulos[i] = i;
        }

        Mesh malha = AssetDatabase.LoadAssetAtPath<Mesh>(
            "Assets/MalhaPontosDiscoRoxo.asset");

        if (malha == null)
        {
            malha = new Mesh();
            AssetDatabase.CreateAsset(
                malha,
                "Assets/MalhaPontosDiscoRoxo.asset");
        }

        malha.Clear();
        malha.vertices = vertices;
        malha.triangles = triangulos;
        malha.RecalculateBounds();

        EditorUtility.SetDirty(malha);
        AssetDatabase.SaveAssets();

        Debug.Log("Malha do disco corrigida!");
    }
}
