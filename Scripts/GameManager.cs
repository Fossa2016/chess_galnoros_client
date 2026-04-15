using Core;
using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    [Inject] private SaveLoadManager _saveLoadManger;

    private CleanupController _cleanupController;

    [Inject]
    public void Construct(CleanupController cleanupController)
    {
        _cleanupController = cleanupController;
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void OnApplicationQuit()
    {
        _cleanupController.DisposeAll(); 
    }
}
