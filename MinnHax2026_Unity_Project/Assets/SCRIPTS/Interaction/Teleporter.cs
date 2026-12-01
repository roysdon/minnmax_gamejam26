using UnityEngine;

// Moves the player to a target location.
public class Teleporter : MonoBehaviour
{
    public Transform target = null;

    public void Teleport(Interact player)
    {
        if (target == null)
        {
            Debug.LogWarning(name + " has a Teleporter with no Target assigned", this);
            return;
        }

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
        }

        player.transform.position = target.position;

        if (controller != null)
        {
            controller.enabled = true;
        }
    }
}
