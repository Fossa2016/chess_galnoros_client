using UnityEngine;

#if UNITY_EDITOR
[ExecuteAlways]
#endif
public class EditorDebugger : MonoBehaviour
{
    [SerializeField] public bool drawCameraBounds;

    private static EditorDebugger _instance;
    public static EditorDebugger Instance => _instance;

    private void OnEnable()
    {
        _instance = this;
    }

    private void OnDisable()
    {
        if (_instance == this)
            _instance = null;
    }
}