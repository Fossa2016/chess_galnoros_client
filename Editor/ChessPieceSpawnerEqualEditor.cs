using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ChessPieceSpawnerEqual))]
public class ChessPieceSpawnerEqualEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        ChessPieceSpawnerEqual spawner = (ChessPieceSpawnerEqual)target;

        if (GUILayout.Button("Spawn Pieces"))
        {
            spawner.SpawnPieces();
        }

        if (GUILayout.Button("Clear Pieces"))
        {
            spawner.SendMessage("ClearPieces");
        }
    }
}