using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class PongBallVisuals : MonoBehaviour
{
    private SpriteRenderer _ballRenderer;
    private TrailRenderer _trail;
    private ParticleSystem _sparks;
    private SpriteRenderer _pulse;
    private PongBallEffect _effect;
    private Color _color = Color.white;

    private void Awake()
    {
        _ballRenderer = GetComponent<SpriteRenderer>();
        CreateTrail();
        CreateSparks();
        CreatePulse();
    }

    private void Update()
    {
        if (_pulse == null || !_pulse.enabled)
        {
            return;
        }

        var wave = (Mathf.Sin(Time.unscaledTime * 5f) + 1f) * 0.5f;
        _pulse.transform.localScale = Vector3.one * Mathf.Lerp(1.35f, 2f, wave);
        var pulseColor = _color;
        pulseColor.a = Mathf.Lerp(0.18f, 0.04f, wave);
        _pulse.color = pulseColor;
    }

    public void Apply(Color color, PongBallEffect effect)
    {
        _color = color;
        _effect = effect;
        _ballRenderer.color = color;

        if (_trail != null)
        {
            _trail.enabled = effect == PongBallEffect.NeonTrail;
            _trail.startColor = color;
            var transparent = color;
            transparent.a = 0f;
            _trail.endColor = transparent;
            if (!_trail.enabled)
            {
                _trail.Clear();
            }
        }

        if (_pulse != null)
        {
            _pulse.enabled = effect == PongBallEffect.Pulse;
        }
    }

    public void PlayImpact()
    {
        if (_effect != PongBallEffect.Spark || _sparks == null)
        {
            return;
        }

        var main = _sparks.main;
        main.startColor = _color;
        _sparks.Emit(14);
    }

    public void ResetVisuals()
    {
        if (_trail != null)
        {
            _trail.Clear();
        }
    }

    private void CreateTrail()
    {
        _trail = gameObject.GetComponent<TrailRenderer>();
        if (_trail == null)
        {
            _trail = gameObject.AddComponent<TrailRenderer>();
        }

        _trail.time = 0.32f;
        _trail.startWidth = 0.45f;
        _trail.endWidth = 0.03f;
        _trail.minVertexDistance = 0.08f;
        _trail.sortingOrder = -1;
        _trail.autodestruct = false;
        _trail.enabled = false;

        var shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            _trail.material = new Material(shader);
        }
    }

    private void CreateSparks()
    {
        var sparksObject = new GameObject("Ball Sparks");
        sparksObject.transform.SetParent(transform, false);
        _sparks = sparksObject.AddComponent<ParticleSystem>();

        var main = _sparks.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = 0.3f;
        main.startLifetime = 0.28f;
        main.startSpeed = 3.2f;
        main.startSize = 0.12f;
        main.maxParticles = 32;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = _sparks.emission;
        emission.enabled = false;

        var shape = _sparks.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.18f;

        var renderer = sparksObject.GetComponent<ParticleSystemRenderer>();
        renderer.sortingOrder = 3;
        var shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            renderer.material = new Material(shader);
        }

        _sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void CreatePulse()
    {
        var pulseObject = new GameObject("Ball Pulse");
        pulseObject.transform.SetParent(transform, false);
        _pulse = pulseObject.AddComponent<SpriteRenderer>();
        _pulse.sprite = _ballRenderer.sprite;
        _pulse.sortingLayerID = _ballRenderer.sortingLayerID;
        _pulse.sortingOrder = _ballRenderer.sortingOrder - 1;
        _pulse.enabled = false;
    }
}
