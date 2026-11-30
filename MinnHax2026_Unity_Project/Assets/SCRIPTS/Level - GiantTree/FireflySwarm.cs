using UnityEngine;

public class FireflySwarm : MonoBehaviour, IResettable
{
    public float fadeTime = 5f;

    public bool IsPlaying { get; private set; }

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    private ParticleSystem[] systems;
    private Material runtimeMaterial;
    private Color fullColor;
    private bool initialized;
    private bool fading;
    private float startTime;

    void Awake()
    {
        Initialize();
        Hide();
    }

    void Initialize()
    {
        if (initialized)
        {
            return;
        }
        initialized = true;
        systems = GetComponentsInChildren<ParticleSystem>(true);
        foreach (ParticleSystem system in systems)
        {
            ParticleSystemRenderer particleRenderer = system.GetComponent<ParticleSystemRenderer>();
            if (runtimeMaterial == null && particleRenderer.sharedMaterial != null)
            {
                runtimeMaterial = new Material(particleRenderer.sharedMaterial);
                fullColor = runtimeMaterial.GetColor(BaseColor);
            }
            if (runtimeMaterial != null)
            {
                particleRenderer.sharedMaterial = runtimeMaterial;
            }
        }
    }

    public void Play()
    {
        Initialize();
        if (IsPlaying)
        {
            return;
        }
        IsPlaying = true;
        fading = true;
        startTime = Time.time;
        SetLevel(0f);
        foreach (ParticleSystem system in systems)
        {
            system.Play(true);
        }
    }

    public void ResetState()
    {
        Initialize();
        Hide();
    }

    void Hide()
    {
        IsPlaying = false;
        fading = false;
        foreach (ParticleSystem system in systems)
        {
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        SetLevel(0f);
    }

    void Update()
    {
        if (!fading)
        {
            return;
        }
        float t = fadeTime > 0f ? Mathf.Clamp01((Time.time - startTime) / fadeTime) : 1f;
        SetLevel(t * t * (3f - 2f * t));
        if (t >= 1f)
        {
            fading = false;
        }
    }

    void SetLevel(float level)
    {
        if (runtimeMaterial != null)
        {
            runtimeMaterial.SetColor(BaseColor, fullColor * level);
        }
    }

    void OnDestroy()
    {
        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
        }
    }
}
