using UnityEngine;

// Grows object smoothly over duration (ex. flower bloom)
public class GrowIn : MonoBehaviour, IResettable
{
    public Transform target = null;

    public float growTime = 0.8f;

    public float overshoot = 1.2f;

    public AudioClip growSound = null;
    [Range(0f, 1f)] public float growVolume = 0.6f;

    public bool IsGrown { get; private set; }

    private Vector3 fullScale;
    private bool initialized;
    private float startTime;
    private bool growing;

    void Awake()
    {
        Initialize();
        if (target != null && !IsGrown)
        {
            target.gameObject.SetActive(false);
        }
    }

    void Initialize()
    {
        if (initialized || target == null)
        {
            return;
        }
        initialized = true;
        fullScale = target.localScale;
    }

    public void Play()
    {
        Initialize();
        if (target == null || IsGrown)
        {
            return;
        }
        IsGrown = true;
        growing = true;
        startTime = Time.time;
        target.localScale = Vector3.zero;
        target.gameObject.SetActive(true);
        if (growSound != null)
        {
            AudioSource.PlayClipAtPoint(growSound, target.position, growVolume);
        }
    }

    public void ResetState()
    {
        Initialize();
        if (target == null)
        {
            return;
        }
        IsGrown = false;
        growing = false;
        target.localScale = fullScale;
        target.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!growing)
        {
            return;
        }
        float t = growTime > 0f ? Mathf.Clamp01((Time.time - startTime) / growTime) : 1f;
        float u = t - 1f;
        float scale = 1f + (overshoot + 1f) * u * u * u + overshoot * u * u;
        target.localScale = fullScale * scale;
        if (t >= 1f)
        {
            target.localScale = fullScale;
            growing = false;
        }
    }
}
