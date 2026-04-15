using UnityEngine;
using Chess;


#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class ChessBoardGenerator : MonoBehaviour
{
    [SerializeField] private GameObject _whiteCellPrefab;
    [SerializeField] private GameObject _blackCellPrefab;
    [SerializeField] private Transform _tCellsContainer;
    [SerializeField] private Transform _tNotationContainer;

    [SerializeField] private int _size = 8;
    [SerializeField] private float _cellSize = 3f;

    [Header("Notation")]
    [SerializeField] private NotationCell3D _notationPrefab;
    [SerializeField] private float _notationOffset = 2.2f;
    [SerializeField] private float _notationY = 0f;
    [SerializeField] private bool _generateNotation = true;
    [SerializeField] private bool _generateTopNotation = true;
    [SerializeField] private bool _generateBottomNotation = true;
    [SerializeField] private bool _generateLeftNotation = true;
    [SerializeField] private bool _generateRightNotation = true;

    [SerializeField] private bool _autoUpdate = false;

    public void GenerateBoard()
    {
        ClearBoard();

        GenerateCells();

        if (_generateNotation)
        {
            GenerateNotation();
        }
    }

    public void ClearBoard()
    {
        while (_tCellsContainer.childCount > 0)
        {
#if UNITY_EDITOR
            DestroyImmediate(_tCellsContainer.GetChild(0).gameObject);
#else
            Destroy(_tCellsContainer.GetChild(0).gameObject);
#endif
        }
        while (_tNotationContainer.childCount > 0)
        {
#if UNITY_EDITOR
            DestroyImmediate(_tNotationContainer.GetChild(0).gameObject);
#else
            Destroy(_tNotationContainer.GetChild(0).gameObject);
#endif
        }
    }

    private void GenerateCells()
    {
        for (int x = 0; x < _size; x++)
        {
            for (int z = 0; z < _size; z++)
            {
                bool isWhite = (x + z) % 2 == 0;
                GameObject prefab = isWhite ? _whiteCellPrefab : _blackCellPrefab;

                Vector3 position = new Vector3(
                    x * (_cellSize - 0.0011f),
                    0,
                    z * (_cellSize - 0.0011f)
                );

#if UNITY_EDITOR
                GameObject cell = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                cell.transform.SetParent(_tCellsContainer);
                cell.transform.localPosition = position;
#else
                GameObject cell = Instantiate(prefab, _tCellsContainer);
                cell.transform.localPosition = position;
#endif
            }
        }
    }

    #region Notation

    private void GenerateNotation()
    {
        float step = _cellSize - 0.0011f;
        float boardMax = (_size - 1) * step;

        for (int i = 0; i < _size; i++)
        { 
            string charLabel = GetFileLabel(_size - 1 - i);
            string numberLabel = (i + 1).ToString();

            float xPos = i * step;
            float zPos = i * step;

            if (_generateRightNotation)
            {
                CreateNotationLabel(
                    numberLabel,
                    new Vector3(xPos, _notationY, - _notationOffset),
                    Quaternion.Euler(0f, 0f, 0f),
                    Quaternion.Euler(90f, -90f, 0f)
                );
            }

            if (_generateLeftNotation)
            {
                CreateNotationLabel(
                    numberLabel,
                    new Vector3(xPos, _notationY, boardMax + _notationOffset),
                    Quaternion.Euler(0f, 0f, 0f),
                    Quaternion.Euler(90f, 90f, 0f)
                );
            }

            if (_generateBottomNotation)
            {
                CreateNotationLabel(
                    charLabel,
                    new Vector3(-_notationOffset, _notationY, zPos),
                    Quaternion.Euler(0f, 90f, 0f),
                    Quaternion.Euler(90f, 0f, 0f)
                );
            }

            if (_generateTopNotation)
            {
                CreateNotationLabel(
                    charLabel,
                    new Vector3(boardMax + _notationOffset, _notationY, zPos),
                    Quaternion.Euler(0f, 90f, 0f),
                    Quaternion.Euler(90f, 180f, 0f)
                );
            }
        }
    }

    private void CreateNotationLabel(string value, Vector3 localPosition, Quaternion localRotation, Quaternion textRotation)
    {
#if UNITY_EDITOR
        NotationCell3D notationCell = (NotationCell3D)PrefabUtility.InstantiatePrefab(_notationPrefab);
        notationCell.transform.SetParent(_tNotationContainer);
#else
        NotationCell3D notationCell = Instantiate(_notationPrefab, _tNotationContainer);
#endif

        notationCell.transform.localPosition = localPosition;
        notationCell.transform.localRotation = localRotation;

        ApplyNotationText(notationCell, value, textRotation);
    }

    private void ApplyNotationText(NotationCell3D notationCell, string value, Quaternion textRotation)
    {
        notationCell.text.text = value;
        notationCell.text.transform.localRotation = textRotation;
    }

    private string GetFileLabel(int index)
    {
        return ((char)('A' + index)).ToString();
    }

    #endregion

    private void OnValidate()
    {
        if (_autoUpdate)
        {
            GenerateBoard();
        }
    }
}