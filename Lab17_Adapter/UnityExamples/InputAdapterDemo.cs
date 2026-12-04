using UnityEngine;
using UnityEngine.InputSystem;
public interface IUnityInputController { float ReadDirection(); }
public sealed class LegacyUnityInputAdapter : IUnityInputController
{
    public float ReadDirection() => (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
}
public sealed class ModernUnityInputAdapter : IUnityInputController
{
    public float ReadDirection()
    {
        var kb = Keyboard.current;
        if (kb == null) return 0;
        return (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
    }
}
public class InputAdapterDemo : MonoBehaviour
{
    [SerializeField] private bool useLegacy = true;
    private readonly IUnityInputController legacy = new LegacyUnityInputAdapter();
    private readonly IUnityInputController modern = new ModernUnityInputAdapter();
    void Update()
    {
        IUnityInputController source = useLegacy ? legacy : modern;
        transform.position += Vector3.right * (source.ReadDirection() * 3f * Time.deltaTime);
    }
}
