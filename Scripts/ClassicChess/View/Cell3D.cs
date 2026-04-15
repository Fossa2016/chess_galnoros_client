namespace Chess
{
    using ClassicChess.ChessLogic;
    using Core.InputSystem;
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    public class Cell3D : MonoBehaviour, IClickable
    {
        public enum CellVisualization { ValidMove, ValidAttack, Check, Checkmate, Default };

        [SerializeField] private MeshRenderer _mesh;
        [SerializeField] private CellVisualizationParameters _prefabNormalMoveView;
        [SerializeField] private CellVisualizationParameters _prefabAttackMoveView;
        [SerializeField] private CellVisualizationParameters _prefabCheckView;
        [SerializeField] private CellVisualizationParameters _prefabStalemateView;
        [SerializeField] private Material _defaultMaterial;

        private CellVisualizationParameters _visualizationContainer;
        private CellVisualization _currentCellVisualization = CellVisualization.Default;
        private Dictionary<CellVisualization, CellVisualizationParameters> _visualizations = new();

        public Cell Cell { get; set; }
        public Action OnCellClick { get; set; }

        public void OnClick() => OnCellClick?.Invoke(); 

        private void Awake()
        {
            _visualizations[CellVisualization.ValidMove] = _prefabNormalMoveView;
            _visualizations[CellVisualization.ValidAttack] = _prefabAttackMoveView;
            _visualizations[CellVisualization.Check] = _prefabCheckView;
            _visualizations[CellVisualization.Checkmate] = _prefabStalemateView;
        }

        // ═══ МОДИФИКАТОР (шах, пат и т.д.) ═══

        public void ApplyVisualization(CellVisualization type)
        {
            if (_currentCellVisualization == CellVisualization.Checkmate) return; // мат всегда светится матом...

            _currentCellVisualization = type;

            if (_visualizationContainer != null)
            {
                Destroy(_visualizationContainer.gameObject);
            }

            if (type == CellVisualization.Default)
            {
                _mesh.material = _defaultMaterial;
                _visualizationContainer = null;
                return;
            }

            _visualizationContainer = Instantiate(_visualizations[type], transform, false);

            _mesh.material = Cell.IsWhiteSquare ? _visualizations[type].WhiteCellMaterial : _visualizations[type].BlackCellMaterial;
        }
    }
}