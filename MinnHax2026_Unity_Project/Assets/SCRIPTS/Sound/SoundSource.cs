using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]

// Something making a sound that listeners can hear and the player can capture.
public class SoundSource : MonoBehaviour
{
    public enum CaptureMode { Take, Record }

    public CaptureMode mode = CaptureMode.Take;

    [SerializeField] private bool isActive = true;

    public bool IsActive => isActive;

    public GameObject heldSoundGraphic = null;

    public SoundSource blockedBy = null;

    [Header("Falls silent near another sound (ex. owl near a hissing snake)")]
    public SoundSource silencedBy = null;
    public float silenceRadius = 4f;
    public float silenceFade = 0.3f;

    private bool silenced;
    private float baseVolume = 1f;

    private AudioSource cachedAudioSource;

    private AudioSource Audio => cachedAudioSource != null ? cachedAudioSource : cachedAudioSource = GetComponent<AudioSource>();

    public AudioClip Clip => Audio.clip;

    public bool IsAudible => isActive && !silenced && Audio.isPlaying && !Audio.mute;

    public bool IsSilenced => silenced;

    private bool IsPlayingIgnoringSilence => isActive && Audio.isPlaying && !Audio.mute;

    public bool IsBlocked => blockedBy != null && blockedBy.IsAudible;

    public bool CanBeCaptured => isActive && !IsBlocked;

    public GameObject pulse;

    public bool IsAudibleNear(Vector3 point, float radius)
    {
        return IsAudible && Vector3.Distance(transform.position, point) <= radius;
    }

    static readonly List<SoundSource> allSources = new List<SoundSource>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetRegistry()
    {
        allSources.Clear();
    }

    private Collider[] colliders;

    public static SoundSource FindNearestAudible(Vector3 center, float radius, AudioClip clip, GameObject ignore = null, bool includeSilenced = false)
    {
        SoundSource nearest = null;
        float nearestDistance = float.MaxValue;
        for (int i = 0; i < allSources.Count; i++)
        {
            SoundSource source = allSources[i];
            bool playing = includeSilenced ? source.IsPlayingIgnoringSilence : source.IsAudible;
            if (source.gameObject == ignore || source.Clip != clip || !playing || !source.ReachesInto(center, radius))
            {
                continue;
            }

            float distance = Vector3.Distance(center, source.transform.position);
            if (distance < nearestDistance)
            {
                nearest = source;
                nearestDistance = distance;
            }
        }
        return nearest;
    }

    bool ReachesInto(Vector3 center, float radius)
    {
        float radiusSquared = radius * radius;
        foreach (Collider c in colliders)
        {
            if (c != null && c.enabled && c.gameObject.activeInHierarchy && c.bounds.SqrDistance(center) <= radiusSquared)
            {
                return true;
            }
        }
        return false;
    }

    void Awake()
    {
        colliders = GetComponentsInChildren<Collider>(true);
        baseVolume = Audio.volume;
        allSources.Add(this);
    }

    void OnDestroy()
    {
        allSources.Remove(this);
    }

    void Start()
    {
        if (!isActive)
        {
            Audio.Stop();
        }
    }

    void Update()
    {
        if (silencedBy == null)
        {
            return;
        }
        silenced = silencedBy.IsAudibleNear(transform.position, silenceRadius);
        float goal = silenced ? 0f : baseVolume;
        float step = baseVolume * Time.deltaTime / Mathf.Max(silenceFade, 0.01f);
        Audio.volume = Mathf.MoveTowards(Audio.volume, goal, step);
    }

    public void Activate()
    {
        if (isActive)
        {
            return;
        }

        isActive = true;
        Audio.Play();
    }

    public void Deactivate()
    {
        if (!isActive)
        {
            return;
        }

        isActive = false;
        Audio.Stop();
    }

    public void ChangeClip(AudioClip newClip)
    {
        AudioSource audioSource = Audio;
        audioSource.clip = newClip;

        if (isActive)
        {
            audioSource.Play();
        }
    }

    public void ResetState(bool active, AudioClip clip)
    {
        AudioSource audioSource = Audio;
        isActive = active;
        audioSource.clip = clip;
        audioSource.mute = false;
        audioSource.volume = baseVolume;
        silenced = false;
        if (active)
        {
            audioSource.Play();
        }
        else
        {
            audioSource.Stop();
        }
    }

    public void Capture()
    {
        if (mode == CaptureMode.Take)
        {
            Audio.mute = true;
        }

        if (pulse != null)
        {
            pulse.SetActive(false);
        }
    }
}
