using UnityEngine;
using UnityEngine.Events;

// A place one particular item fits; it snaps into place when brought close.
public class ItemSocket : MonoBehaviour
{
    public GameObject item = null;

    public Transform snapPoint = null;
    public float radius = 0.8f;

    public string placedMessage = "";
    public UnityEvent onPlaced = new UnityEvent();

    public bool IsPlaced { get; private set; }

    private float nextCheckTime;

    void Update()
    {
        if (IsPlaced || item == null || !item.activeInHierarchy || Time.time < nextCheckTime)
        {
            return;
        }
        nextCheckTime = Time.time + 0.2f;

        Transform snap = snapPoint != null ? snapPoint : transform;
        if (Vector3.Distance(item.transform.position, snap.position) <= radius)
        {
            Place(snap);
        }
    }

    void Place(Transform snap)
    {
        IsPlaced = true;
        if (Interact.Local != null && Interact.Local.HeldObject == item)
        {
            Interact.Local.DropHeld();
        }
        item.tag = "Untagged";
        if (item.TryGetComponent(out Rigidbody body))
        {
            body.isKinematic = true;
        }
        item.transform.SetParent(snap, false);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;

        onPlaced.Invoke();
        if (placedMessage.Length > 0)
        {
            Interact.Announce(snap.position, placedMessage, 40f);
        }
    }
}
