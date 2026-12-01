using UnityEngine;

public class BandMember : MonoBehaviour
{
    public GameObject player = null;

    public AudioSource part = null;
    public float partVolume = 0.8f;
    public float fadeTime = 1.5f;

    public GameObject glow = null;

    public Transform spot = null;

    public Band band = null;

    public bool IsPlaying { get; private set; }

    private string startTag;
    private bool startKinematic;
    private float targetVolume;
    private float fadeOutTime;

    void Awake()
    {
        if (player != null)
        {
            startTag = player.tag;
            startKinematic = player.TryGetComponent(out Rigidbody body) && body.isKinematic;
        }
    }

    public void Join()
    {
        if (IsPlaying || player == null)
        {
            return;
        }
        IsPlaying = true;

        if (Interact.Local != null && Interact.Local.HeldObject == player)
        {
            Interact.Local.DropHeld();
        }
        player.tag = "Untagged";
        float facingYawOffset = 0f;
        if (player.TryGetComponent(out SoundFollower follower))
        {
            follower.enabled = false;
            facingYawOffset = follower.facingYawOffset;
        }
        if (player.TryGetComponent(out Rigidbody body))
        {
            body.isKinematic = true;
        }
        if (spot != null)
        {
            player.transform.SetParent(spot, false);
            player.transform.localPosition = Vector3.zero;
            player.transform.localRotation = Quaternion.Euler(0f, facingYawOffset, 0f);
        }

        if (player.TryGetComponent(out SoundSource call))
        {
            call.Deactivate();
        }
        if (TryGetComponent(out GlowReaction glowReaction))
        {
            glowReaction.Play();
        }
        else if (glow != null)
        {
            glow.SetActive(true);
        }
        targetVolume = partVolume;

        if (band != null)
        {
            band.MemberJoined();
        }
    }

    public void FadeOut(float seconds)
    {
        targetVolume = 0f;
        fadeOutTime = seconds;
    }

    public void ResetState()
    {
        IsPlaying = false;
        targetVolume = 0f;
        fadeOutTime = 0f;
        if (part != null)
        {
            part.volume = 0f;
        }
        if (player != null)
        {
            player.tag = startTag;
            if (player.TryGetComponent(out SoundFollower follower))
            {
                follower.enabled = true;
            }
            if (player.TryGetComponent(out Rigidbody body))
            {
                body.isKinematic = startKinematic;
            }
        }
    }

    void Update()
    {
        if (part != null && part.volume != targetVolume)
        {
            float time = fadeOutTime > 0f ? fadeOutTime : fadeTime;
            part.volume = Mathf.MoveTowards(part.volume, targetVolume, partVolume / Mathf.Max(time, 0.01f) * Time.deltaTime);
        }
    }
}
