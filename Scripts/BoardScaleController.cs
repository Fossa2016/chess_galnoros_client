using UnityEngine;


[ExecuteAlways]
public class BoardScaleController : MonoBehaviour
{
    [SerializeField] private RectTransform _rtUI;
    [SerializeField, Range(0, 1)] private float _fractionYSizeBoardFromScreen = 0.8f;

    private void ResizeBoard()
    {
    }

    private void OnRectTransformDimensionsChange()
    {
        ResizeBoard();
    }
}
