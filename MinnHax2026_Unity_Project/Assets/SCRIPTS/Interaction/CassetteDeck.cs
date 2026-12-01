using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CassetteDeck : MonoBehaviour
{
    public AudioClip insertSound = null;
    public string unlockedMessage = "Sound Recording Unlocked!";

    public bool Unlocked { get; private set; }

    void Start()
    {
        SetSoundTools(Interact.Local, false);
    }

    public void Use(Interact player)
    {
        if (Unlocked)
        {
            return;
        }
        Unlocked = true;
        if (insertSound != null)
        {
            AudioSource own = GetComponent<AudioSource>();
            AudioSource.PlayClipAtPoint(insertSound, transform.position, own != null ? own.volume : 1f);
        }
        SetSoundTools(player, true);
        if (player != null)
        {
            player.ShowMessage(unlockedMessage, 3f);
        }
        gameObject.SetActive(false);
    }

    static void SetSoundTools(Interact player, bool on)
    {
        if (player == null)
        {
            return;
        }
        player.canCaptureSounds = on;
        player.canPlaySounds = on;
    }
}
