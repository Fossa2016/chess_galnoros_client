using UnityEngine;
using ClassicChess.ChessLogic;
using System;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ChessPieceSpawnerEqual : MonoBehaviour
{
    [SerializeField] private Transform _boardCells; // объект с клетками
    [SerializeField] private int _boardSize = 8;
    [SerializeField] Material _blackFigureMaterial;
    [SerializeField] Material _whiteFigureMaterial;    

    [Header("Figures")]
    [SerializeField] private Figure3D _pawn;
    [SerializeField] private Figure3D _rook;
    [SerializeField] private Figure3D _knight;
    [SerializeField] private Figure3D _bishop;
    [SerializeField] private Figure3D _queen;
    [SerializeField] private Figure3D _king;

    [SerializeField] private float pieceYOffset = C.NumValues.StringPieceYOffset;

    public void SpawnPieces()
    {
        ClearPieces();

        SpawnWhite();
        SpawnBlack();
    }

    
    // Уничтожает старый визуал, спавнит новый на ту же клетку.
    public Figure3D Replace(Figure3D oldView, PieceType newType, PieceColor color)
    {
        Transform cellTransform = oldView.transform.parent; // клетка
        bool shouldRotate = color == PieceColor.Black;

        // Уничтожаем старый
        Destroy(oldView.gameObject);

        // Спавним новый
        Figure3D prefab = GetPrefab(newType);
        Figure3D newView = Instantiate(prefab, cellTransform);
        newView.transform.localPosition = new Vector3(0, pieceYOffset, 0);
        newView.SetColour(color);

        // Материал
        Material mat = color == PieceColor.White ? _whiteFigureMaterial : _blackFigureMaterial;
        foreach (MeshRenderer mesh in newView.GetAllMeshes())
        {
            mesh.sharedMaterial = mat;
        }

        // Поворот для чёрных
        if (shouldRotate)
        {
            newView.transform.localRotation = Quaternion.Euler(0, 180, 0);
        }

        return newView;
    }

    
    // Спавнит фигуру на клетку (без уничтожения старой).    
    public Figure3D Spawn(Transform cellTransform, PieceType type, PieceColor color)
    {
        Figure3D prefab = GetPrefab(type);
        bool shouldRotate = color == PieceColor.Black;

        Figure3D newView = Instantiate(prefab, cellTransform);
        newView.transform.localPosition = new Vector3(0, pieceYOffset, 0);
        newView.SetColour(color);

        Material mat = color == PieceColor.White ? _whiteFigureMaterial : _blackFigureMaterial;
        foreach (MeshRenderer mesh in newView.GetAllMeshes())
        {
            mesh.sharedMaterial = mat;
        }

        if (shouldRotate)
        {
            newView.transform.localRotation = Quaternion.Euler(0, 180, 0);
        }

        return newView;
    }

    private Figure3D GetPrefab(PieceType type)
    {
        return type switch
        {
            PieceType.Pawn => _pawn,
            PieceType.Rook => _rook,
            PieceType.Knight => _knight,
            PieceType.Bishop => _bishop,
            PieceType.Queen => _queen,
            PieceType.King => _king,
            _ => throw new ArgumentException($"Unknown PieceType: {type}")
        };
    }



    private void SpawnWhite()
    {
        // Пешки
        for (int i = 0; i < _boardSize; i++)
        {
            SpawnOnCell(1, i, _pawn, _whiteFigureMaterial, false, PieceColor.White);
        }

        SpawnBackRow(0, PieceColor.White);
    }

    private void SpawnBlack()
    {
        for (int i = 0; i < _boardSize; i++)
        {
            SpawnOnCell(6, i, _pawn, _blackFigureMaterial, true, PieceColor.Black);
        }

        SpawnBackRow(7, PieceColor.Black);
    }

    private void SpawnBackRow(int row, PieceColor colour)
    {
        Material material = colour == PieceColor.White ? _whiteFigureMaterial : _blackFigureMaterial;

        bool shouldRotate = colour == PieceColor.Black;

        SpawnOnCell(row, 0, _rook, material, shouldRotate, colour);
        SpawnOnCell(row, 7, _rook, material, shouldRotate, colour);

        SpawnOnCell(row, 1, _knight, material, shouldRotate, colour);
        SpawnOnCell(row, 6, _knight, material, shouldRotate, colour);

        SpawnOnCell(row, 2, _bishop, material, shouldRotate, colour);
        SpawnOnCell(row, 5, _bishop, material, shouldRotate, colour);

        SpawnOnCell(row, 3, _queen, material, shouldRotate, colour);
        SpawnOnCell(row, 4, _king, material, shouldRotate, colour);
    }

    private void SpawnOnCell(int x, int z, Figure3D prefab, Material material, bool shouldRotate, PieceColor colour)
    {
        int index = x * _boardSize + z;

        if (index >= _boardCells.childCount) return;

        Transform cell = _boardCells.GetChild(index);

#if UNITY_EDITOR
        Figure3D piece = (Figure3D)PrefabUtility.InstantiatePrefab(prefab);
#else
        Figure3D piece = Instantiate(prefab);
#endif
        piece.transform.SetParent(cell);
        piece.transform.localPosition = new Vector3(0, pieceYOffset, 0);
        piece.SetColour(colour);

        foreach (MeshRenderer mesh in piece.GetAllMeshes())
        {
            mesh.sharedMaterial = material;
        }

        if (shouldRotate)
        {
            piece.transform.localRotation = Quaternion.Euler(0, 180, 0); // вращаем по х на 180 градусов.
        }
    }

    private void ClearPieces()
    {
        foreach (Transform cell in _boardCells)
        {
            foreach (Transform child in cell)
            {
#if UNITY_EDITOR
                DestroyImmediate(child.gameObject);
#else
                Destroy(child.gameObject);
#endif
            }
        }
    }
}