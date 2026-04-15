namespace Chess
{
    using ClassicChess.ChessLogic;
    using Core.InputSystem;
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    public class Cell3DL : MonoBehaviour, IClickable
    {
        [SerializeField] private MeshRenderer _mesh;
        [SerializeField] private GameObject _prefabNormalMoveView;
        [SerializeField] private GameObject _prefabAttackMoveView;
        [SerializeField] private GameObject _prefabCheckView;
        [SerializeField] private GameObject _prefabStalemateView;
        [SerializeField] private Light _light;
        [SerializeField] private CellTheme _theme; // своя для чёрной/белой клетки
        [SerializeField] private List<ParticleSystem> _particles;

        private GameObject _particleContainer;
        private List<ParticleSystemRenderer> _particleRenderers = new();
        private CellModificator _activeModificator;

        public Cell Cell { get; set; }
        public Action OnCellClick { get; set; }

        public void OnClick() => OnCellClick?.Invoke();

        private void Awake()
        {
            foreach (var particle in _particles)
                _particleRenderers.Add(particle.GetComponent<ParticleSystemRenderer>());
        }

        // ═══ МОДИФИКАТОР (шах, пат и т.д.) ═══

        public void ApplyModificator(CellModificator mod)
        {
            _activeModificator = mod;

            _mesh.material = mod.MaterialCell;
            _light.color = mod.LightColour;

            SetParticles(true, mod.MaterialParticles, mod.NoiseStrength, true);

            foreach (var particle in _particles)
            {
                particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

                var main = particle.main;
                main.startLifetime = mod.StartLifeTime;
                main.startSpeed = mod.StartSpeed;
                main.duration = mod.Duration;

                // Размер
                if (mod.Use3D)
                {
                    main.startSize3D = true;
                    main.startSizeX = mod.Size3D.x;
                    main.startSizeY = mod.Size3D.y;
                    main.startSizeZ = mod.Size3D.z;
                }
                else
                {
                    main.startSize3D = false;
                    main.startSize = mod.StartSize;
                }

                var emission = particle.emission;
                emission.rateOverTime = mod.RateOverTime;

                particle.Play();
            }
        }

        public void ResetModificator()
        {
            _activeModificator = null;
            SetDefaultVisualization();
        }

        // ═══ ПОДСВЕТКА ХОДОВ ═══

        public void SetValidMoveVisualization()
        {
            _mesh.material = _theme.ValidMove;
            _light.color = _theme.MoveColourCellLight;
            SetParticles(true, _theme.MaterialMoveParticiple, 0.1f, false);
        }

        public void SetValidAttackVisualization()
        {
            _mesh.material = _theme.ValidAttack;
            _light.color = _theme.AttackColourCellLight;
            SetParticles(true, _theme.MaterialAttackParticiple, 0.16f, true);
        }

        public void SetDefaultVisualization()
        {
            if (_activeModificator != null)
            {
                // Модификатор активен — возвращаемся к нему, а не к теме
                ApplyModificator(_activeModificator);
                return;
            }

            _mesh.material = _theme.Default;
            SetParticles(false, null, 0f, false);
        }

        // ═══ ЧАСТИЦЫ ═══

        private void SetParticles(bool active, Material material, float noiseStrength, bool aggressive)
        {
            if (_particleContainer != null)
                _particleContainer.SetActive(active);

            if (!active) return;

            foreach (var pr in _particleRenderers)
                pr.material = material;

            foreach (var particle in _particles)
            {
                var lights = particle.lights;
                lights.enabled = aggressive;

                var colorOverLifetime = particle.colorOverLifetime;
                colorOverLifetime.enabled = aggressive;

                var noise = particle.noise;
                noise.strength = noiseStrength;
            }
        }
    }
}