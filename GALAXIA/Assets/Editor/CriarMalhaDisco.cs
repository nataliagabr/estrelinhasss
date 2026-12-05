
using UnityEngine;
using UnityEditor;

public static class CriarMalhaDisco
{
    [MenuItem("Galaxia Roxa/Criar malha do disco")]
    public static void Criar()
    {
        const int quantidade = 6200;
        const float raio = 7.8f;
        const float espessura = 0.10f;

        Vector3[] vertices = new Vector3[quantidade];

        for (int i = 0; i < quantidade; i++)
        {
            float t = (i + 0.5f) / quantidade;
            float r = Mathf.Sqrt(t) * raio;
            float angulo = i * 2.39996323f;

            float x = Mathf.Cos(angulo) * r;
            float y = Mathf.Sin(angulo) * r;
            float z = Random.Range(-espessura, espessura);

            vertices[i] = new Vector3(x, y, z);
        }

        Mesh malha = new Mesh();
        malha.name = "MalhaPontosDiscoRoxo";
        malha.indexFormat =
            UnityEngine.Rendering.IndexFormat.UInt32;
        malha.vertices = vertices;
        malha.bounds = new Bounds(
            Vector3.zero,
            new Vector3(raio * 2, raio * 2, espessura * 2)
        );

        AssetDatabase.CreateAsset(
            malha,
            "Assets/MalhaPontosDiscoRoxo.asset"
        );

        AssetDatabase.SaveAssets();
        Debug.Log("Malha do disco criada!");
    }
}
