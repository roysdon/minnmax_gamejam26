using UnityEngine;

// Keeps some colliders off until this object's PathFollower reaches its last waypoint (ex. a stowed bridge's side walls)
[RequireComponent(typeof(PathFollower))]
public class CollidersWhenArrived : MonoBehaviour
{
    public Collider[] colliders = new Collider[0];

    private PathFollower follower;
    private bool solid = true;

    void Awake()
    {
        follower = GetComponent<PathFollower>();
        Apply(false);
    }

    void Update()
    {
        bool arrived = follower.HasArrived;
        if (arrived != solid)
        {
            Apply(arrived);
        }
    }

    void Apply(bool on)
    {
        solid = on;
        foreach (Collider c in colliders)
        {
            if (c != null)
            {
                c.enabled = on;
            }
        }
    }
}
