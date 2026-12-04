using UnityEngine;
public class ArtifactCloneDemo : MonoBehaviour
{
    [SerializeField] private ArtifactTemplate prototype;
    private ArtifactTemplate copy;
    private void Start()
    {
        if (!prototype) return;
        copy = prototype.Clone();
        copy.power += 10;
        Debug.Log($"Original: {prototype.power}; Clone: {copy.power}");
    }
    private void OnDestroy() { if (copy) Destroy(copy); }
}
