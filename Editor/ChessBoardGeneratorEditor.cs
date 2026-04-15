using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ChessBoardGenerator))]
public class ChessBoardGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        ChessBoardGenerator generator = (ChessBoardGenerator)target;

        if (GUILayout.Button("Generate Board"))
        {
            generator.GenerateBoard();
        }

        if (GUILayout.Button("Clear Board"))
        {
            generator.ClearBoard();
        }
    }
}