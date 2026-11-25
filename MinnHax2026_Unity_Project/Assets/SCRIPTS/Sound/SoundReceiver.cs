using UnityEngine;
using UnityEngine.Events;

// A listener that is solved by hearing its sound nearby or played back.
public class SoundReceiver : MonoBehaviour
{
    public AudioClip requiredSound = null;

    public UnityEvent onSolved = new UnityEvent();

    public bool completesPuzzle = false;

    [Header("Hearing nearby sounds")]
    public float hearingRadius = 0f;

    public bool acceptsPlayback = true;

    public SoundSource blockedBy = null;
    public float blockRadius = 6f;

    [Header("Waiting on other listeners")]
    public SoundReceiver[] requires = new SoundReceiver[0];
    public UnityEvent onReady = new UnityEvent();

    [Header("Feedback (HUD messages)")]
    public string heardMessage = "";
    public string blockedMessage = "";
    public string readyMessage = "";

    private bool isSolved;
    private bool isReady;
    private float nextCheckTime;
    private float nextBlockedMessageTime;

    public bool IsSolved => isSolved;

    public bool IsReady => isReady || requires.Length == 0;

    public bool IsBlocked => blockedBy != null && blockedBy.IsAudibleNear(transform.position, blockRadius);

    public bool Accepts(AudioClip clip)
    {
        return acceptsPlayback && IsReady && !isSolved && clip == requiredSound;
    }

    public void Solve()
    {
        isSolved = true;
        onSolved.Invoke();
        if (completesPuzzle && Interact.Local != null)
        {
            Interact.Local.PlayPuzzleComplete();
        }
    }

    public void ResetState()
    {
        isSolved = false;
        isReady = false;
        nextCheckTime = 0f;
        nextBlockedMessageTime = 0f;
    }

    void Update()
    {
        if (isSolved || Time.time < nextCheckTime)
        {
            return;
        }

        nextCheckTime = Time.time + 0.2f;

        if (!IsReady)
        {
            foreach (SoundReceiver required in requires)
            {
                if (required != null && !required.IsSolved)
                {
                    return;
                }
            }
            isReady = true;
            onReady.Invoke();
            Interact.Announce(transform.position, readyMessage);
        }

        if (hearingRadius <= 0f)
        {
            return;
        }

        // A silenced source (ex. the owl hushed by the snake) still counts as "here but blocked"
        SoundSource nearby = SoundSource.FindNearestAudible(transform.position, hearingRadius, requiredSound, gameObject, true);
        if (nearby == null)
        {
            return;
        }

        if (IsBlocked || nearby.IsSilenced)
        {
            if (blockedMessage.Length > 0 && Time.time >= nextBlockedMessageTime)
            {
                nextBlockedMessageTime = Time.time + 4f;
                Interact.Announce(transform.position, blockedMessage);
            }
            return;
        }

        Solve();
        Interact.Announce(transform.position, heardMessage);
    }
}
