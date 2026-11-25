using UnityEngine;
using UnityEngine.Events;

// Fires events when a held object is picked up or dropped.
public class Pickupable : MonoBehaviour
{
    public string displayName = "";

    public UnityEvent onPickedUp = new UnityEvent();

    public UnityEvent onDropped = new UnityEvent();

    public void PickedUp()
    {
        onPickedUp.Invoke();
    }

    public void Dropped()
    {
        onDropped.Invoke();
    }
}
