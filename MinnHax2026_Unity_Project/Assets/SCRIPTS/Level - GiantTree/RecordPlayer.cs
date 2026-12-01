using UnityEngine;

public class RecordPlayer : MonoBehaviour
{
    public AudioSource song = null;

    public AudioClip startSound = null;
    public float delay = 3f;
    public float fadeIn = 2f;

    private float songVolume = 1f;
    private float startTime = -1f;
    private AudioSource needle;

    void Awake()
    {
        if (song == null)
        {
            return;
        }
        songVolume = song.volume;
        needle = gameObject.AddComponent<AudioSource>();
        needle.playOnAwake = false;
        needle.volume = songVolume;
        needle.spatialBlend = song.spatialBlend;
        needle.rolloffMode = song.rolloffMode;
        needle.minDistance = song.minDistance;
        needle.maxDistance = song.maxDistance;
        needle.outputAudioMixerGroup = song.outputAudioMixerGroup;
    }

    public void Play()
    {
        if (startTime >= 0f || song == null)
        {
            return;
        }
        if (startSound != null && needle != null)
        {
            needle.PlayOneShot(startSound);
        }
        song.loop = true;
        song.timeSamples = 0;
        song.volume = 0f;
        song.PlayScheduled(AudioSettings.dspTime + delay);
        startTime = Time.time + delay;
    }

    void Update()
    {
        if (startTime < 0f || song == null || song.volume >= songVolume)
        {
            return;
        }
        float level = Mathf.Clamp01((Time.time - startTime) / Mathf.Max(fadeIn, 0.01f));
        song.volume = songVolume * level;
    }

    public void ResetPlayer()
    {
        startTime = -1f;
        if (needle != null)
        {
            needle.Stop();
        }
        if (song != null)
        {
            song.Stop();
            song.volume = songVolume;
        }
    }
}
