using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Core;
using System;

public class SceneController
{
    public string currentScene;

    private CleanupController _cleanupController;

    public SceneController(CleanupController cleanupController)
    {
        _cleanupController = cleanupController;
    }


    public void ChangeScene(string targetScene)
    {        
        try
        {
            _cleanupController.DisposeSceneDisposes();
        }
        catch(Exception e)
        {
            Logg.Log("Œÿ»¡ ¿!!! !!!");
            Logg.Log(e.Message);
            Logg.Log(e.Data);
            Logg.Log(e.StackTrace);
        }

        if (SceneManager.GetActiveScene().ToString() != targetScene)
        {
            SceneManager.LoadScene(targetScene.ToString());
        }
    }
}
