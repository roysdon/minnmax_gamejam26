using UnityEngine;

// Fades in and pulses a glowing ring around an object (objective complete marker)
public class GlowReaction : MonoBehaviour, IResettable
{
    public GameObject glow = null;

    public float fadeTime = 0.6f;

    [Range(0f, 1f)] public float popFrom = 0.6f;

    public float pulseAmount = 0.15f;
    public float pulseSpeed = 0.5f;

    public bool IsLit { get; private set; }

    private Light[] lights;
    private float[] intensities;
    private Vector3 fullScale;
    private bool initialized;
    private float litTime;

    void Awake()
    {
        Initialize();
    }

    void Initialize()
    {
        if (initialized || glow == null)
        {
            return;
        }
        initialized = true;
        lights = glow.GetComponentsInChildren<Light>(true);
        intensities = new float[lights.Length];
        for (int i = 0; i < lights.Length; i++)
        {
            intensities[i] = lights[i].intensity;
        }
        fullScale = glow.transform.localScale;
    }

    public void Play()
    {
        Initialize();
        if (glow == null || IsLit)
        {
            return;
        }
        IsLit = true;
        litTime = Time.time;
        glow.SetActive(true);
        Apply(0f);
    }

    public void ResetState()
    {
        Initialize();
        IsLit = false;
        if (glow == null)
        {
            return;
        }
        glow.transform.localScale = fullScale;
        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].intensity = intensities[i];
        }
        glow.SetActive(false);
    }

    void Update()
    {
        if (!IsLit)
        {
            return;
        }
        Apply(fadeTime > 0f ? Mathf.Clamp01((Time.time - litTime) / fadeTime) : 1f);
    }

    void Apply(float progress)
    {
        float eased = 1f - Mathf.Pow(1f - progress, 3f);
        glow.transform.localScale = fullScale * Mathf.Lerp(popFrom, 1f, eased);

        float pulse = 1f;
        if (progress >= 1f && pulseAmount > 0f)
        {
            float time = Time.time - litTime - fadeTime;
            pulse = 1f + pulseAmount * Mathf.Sin(time * pulseSpeed * 2f * Mathf.PI);
        }
        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].intensity = intensities[i] * eased * pulse;
        }
    }
}
