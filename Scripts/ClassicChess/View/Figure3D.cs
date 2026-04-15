using Chess;
using ClassicChess.ChessLogic;
using Core;
using Core.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Figure3D : MonoBehaviour, IClickable
{
    public List<MeshRenderer> meshes;

    [SerializeField] private PieceType _pieceType;
    [SerializeField] private Transform _meshContainer;
    [SerializeField] private PieceColor _pieceColor;
    [SerializeField] private Collider _collider;
    [SerializeField] private RemoteDragFollower _dragFollower;

    private bool _unclickable;
    private ChessPiece _piece;

    public PieceType PieceType => _pieceType;
    public PieceColor PieceColor => _pieceColor;
    public ChessPiece Piece => _piece;
    public bool IsDragging => _dragFollower.enabled;


    private void Update()
    {
        if (_piece == null) return; // когда интро
        
        _piece.Update();
    }

    // подразумевается, что у всех дочерних элементов _meshContainer есть MeshRenderer. Если же дочерних элментов нет, то у самого _meshContainer есть MeshRenderer
    public List<MeshRenderer> GetAllMeshes()
    {
        if (meshes == null || meshes.Count == 0)
        {
            if (_meshContainer == null)
            {
                Debug.Log("Mesh isn't provided");
                return null;
            }

            meshes = new();

            if (_meshContainer.childCount == 0)
            {
                meshes.Add(_meshContainer.GetComponent<MeshRenderer>());
            }
            else
            {
                foreach (Transform t in _meshContainer)
                {
                    meshes.Add(t.GetComponent<MeshRenderer>()); 
                }
            }
        }

        return meshes;
    }

    public void SetColour(PieceColor colour)
    {
        _pieceColor = colour;
    }
    public void SetPiece(ChessPiece piece)
    {
        _piece = piece;
    }

    public void SetUnclickable(bool value)
    {
        _unclickable = value;
        _collider.enabled = !value;
    }

    public void OnClick()
    {
        Logg.Log("Clicked on " + this);

        _piece.FigureWasClicked();
    }

    public void StartDrag(Vector3 startPos)
    {
        _dragFollower.StartDrag(startPos);
        _dragFollower.enabled = true;
    }

    public void UpdateTarget(Vector3 newTarget)
    {
        _dragFollower.UpdateTarget(newTarget);
    }

    public void StopDrag(Vector3 returnPos)
    {
        transform.position = returnPos;
        _dragFollower.StopDrag(returnPos);
        _dragFollower.enabled = false;
    }

}
