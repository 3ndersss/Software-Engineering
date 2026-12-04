using UnityEngine;
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int count = 6;
    private void Start()
    {
        if (!enemyPrefab) { Debug.LogWarning("Assign enemy prefab"); return; }
        for (int i = 0; i < count; i++)
        {
            var clone = Instantiate(enemyPrefab, transform.position + Vector3.right * (i * 2f), Quaternion.identity);
            clone.name = "Enemy_" + i;
            clone.transform.localScale *= 1f + i * 0.1f;
            var renderer = clone.GetComponentInChildren<Renderer>();
            if (renderer) renderer.material.color = Color.HSVToRGB((i * 0.17f) % 1f, 0.7f, 0.9f);
            Debug.Log("Created clone: " + clone.name);
        }
    }
}
