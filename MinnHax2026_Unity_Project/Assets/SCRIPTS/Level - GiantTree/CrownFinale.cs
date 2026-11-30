using UnityEngine;

public class CrownFinale : MonoBehaviour, IResettable
{
    public AudioSource rumble = null;
    public float shakeDuration = 5f;
    public float shakeStrength = 1f;

    public TypewriterText message = null;
    public float messageDelay = 5f;

    private bool played;
    private float messageAt = -1f;

    public void Play()
    {
        if (played)
        {
            return;
        }
        played = true;
        if (rumble != null)
        {
            rumble.Play();
        }
        ScreenShake.Shake(shakeDuration, shakeStrength);
        messageAt = Time.time + messageDelay;
    }

    public void ResetState()
    {
        played = false;
        messageAt = -1f;
        if (rumble != null)
        {
            rumble.Stop();
        }
        ScreenShake.Stop();
        if (message != null)
        {
            message.Hide();
        }
    }

    void Update()
    {
        if (messageAt >= 0f && Time.time >= messageAt)
        {
            messageAt = -1f;
            if (message != null)
            {
                message.Show();
            }
        }
    }
}
