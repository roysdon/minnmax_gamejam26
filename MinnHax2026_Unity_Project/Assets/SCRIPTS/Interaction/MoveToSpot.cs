using UnityEngine;

// Settles an object onto a spot when triggered.
public class MoveToSpot : MonoBehaviour, IResettable
{
    public GameObject target = null;
    public Transform spot = null;

    public bool IsPlaced { get; private set; }

    private string startTag;
    private bool startKinematic;
    private bool followerWasEnabled;

    void Awake()
    {
        if (target != null)
        {
            startTag = target.tag;
            startKinematic = target.TryGetComponent(out Rigidbody body) && body.isKinematic;
            followerWasEnabled = target.TryGetComponent(out SoundFollower follower) && follower.enabled;
        }
    }

    public void Place()
    {
        if (IsPlaced || target == null || spot == null)
        {
            return;
        }
        IsPlaced = true;

        if (Interact.Local != null && Interact.Local.HeldObject == target)
        {
            Interact.Local.DropHeld();
        }
        target.tag = "Untagged";

        float facingYawOffset = 0f;
        if (target.TryGetComponent(out SoundFollower follower))
        {
            follower.enabled = false;
            facingYawOffset = follower.facingYawOffset;
        }
        if (target.TryGetComponent(out Rigidbody body))
        {
            body.isKinematic = true;
        }
        target.transform.SetParent(spot, false);
        target.transform.localPosition = Vector3.zero;
        target.transform.localRotation = Quaternion.Euler(0f, facingYawOffset, 0f);
    }

    public void ResetState()
    {
        IsPlaced = false;
        if (target == null)
        {
            return;
        }
        target.tag = startTag;
        if (target.TryGetComponent(out SoundFollower follower))
        {
            follower.enabled = followerWasEnabled;
        }
        if (target.TryGetComponent(out Rigidbody body))
        {
            body.isKinematic = startKinematic;
        }
    }
}
