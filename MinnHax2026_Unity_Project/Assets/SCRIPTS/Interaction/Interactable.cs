using UnityEngine;
using UnityEngine.Events;

// Something the player can use with E: shows a prompt and fires an event.
public class Interactable : MonoBehaviour
{
    public string prompt = "[E] Interact";

    public UnityEvent<Interact> onInteract = new UnityEvent<Interact>();

    public void Use(Interact player)
    {
        onInteract.Invoke(player);
    }
}
