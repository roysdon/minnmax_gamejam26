using UnityEngine;
using UnityEngine.Events;

public class Band : MonoBehaviour
{
    public BandMember[] members = new BandMember[0];

    public UnityEvent onAllPlaying = new UnityEvent();

    private bool allPlaying;

    void Start()
    {
        double startTime = AudioSettings.dspTime + 0.2;
        foreach (BandMember member in members)
        {
            if (member != null && member.part != null)
            {
                member.part.loop = true;
                member.part.volume = 0f;
                member.part.PlayScheduled(startTime);
            }
        }
    }

    public void MemberJoined()
    {
        if (allPlaying)
        {
            return;
        }
        foreach (BandMember member in members)
        {
            if (member != null && !member.IsPlaying)
            {
                return;
            }
        }
        allPlaying = true;
        onAllPlaying.Invoke();
    }

    public void PlayInTime(AudioSource source)
    {
        if (source == null)
        {
            return;
        }
        source.loop = true;
        source.Play();
        foreach (BandMember member in members)
        {
            if (member != null && member.part != null && member.part.isPlaying)
            {
                source.timeSamples = member.part.timeSamples % Mathf.Max(1, source.clip.samples);
                return;
            }
        }
    }

    public void FadeOut(float seconds)
    {
        foreach (BandMember member in members)
        {
            if (member != null)
            {
                member.FadeOut(seconds);
            }
        }
    }

    public void ResetState()
    {
        allPlaying = false;
    }
}
