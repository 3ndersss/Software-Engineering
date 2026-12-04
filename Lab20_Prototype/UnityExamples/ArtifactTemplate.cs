using UnityEngine;
[CreateAssetMenu(menuName="Lab20/Artifact Template")]
public class ArtifactTemplate : ScriptableObject
{
    public string artifactName;
    public int power;
    public string[] effects;
    public ArtifactTemplate Clone()
    {
        var clone = Instantiate(this);
        clone.effects = effects == null ? new string[0] : (string[])effects.Clone();
        return clone;
    }
}
