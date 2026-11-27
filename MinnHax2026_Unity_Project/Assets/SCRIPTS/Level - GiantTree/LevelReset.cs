using System.Collections.Generic;
using UnityEngine;

public class LevelReset : MonoBehaviour
{
    public float fallDistance = 5f;

    struct Pose
    {
        public Transform parent;
        public Vector3 localPosition;
        public Quaternion localRotation;
        public bool active;
    }

    readonly Dictionary<Transform, Pose> poses = new Dictionary<Transform, Pose>();
    readonly List<(SoundSource source, bool active, AudioClip clip)> sounds = new List<(SoundSource, bool, AudioClip)>();
    readonly List<(Rigidbody body, bool useGravity)> bodies = new List<(Rigidbody, bool)>();
    readonly List<Transform> movers = new List<Transform>();
    float nextFallCheckTime;

    void Start()
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child == transform)
            {
                continue;
            }
            poses[child] = new Pose
            {
                parent = child.parent,
                localPosition = child.localPosition,
                localRotation = child.localRotation,
                active = child.gameObject.activeSelf,
            };
        }

        foreach (SoundSource source in GetComponentsInChildren<SoundSource>(true))
        {
            sounds.Add((source, source.IsActive, source.Clip));
        }
        foreach (Rigidbody body in GetComponentsInChildren<Rigidbody>(true))
        {
            bodies.Add((body, body.useGravity));
            movers.Add(body.transform);
        }
        foreach (SoundFollower follower in GetComponentsInChildren<SoundFollower>(true))
        {
            movers.Add(follower.transform);
        }
    }

    public void ResetLevel(Interact player)
    {
        if (player != null && player.HeldObject != null && poses.ContainsKey(player.HeldObject.transform))
        {
            player.DropHeld();
        }

        foreach (KeyValuePair<Transform, Pose> entry in poses)
        {
            Restore(entry.Key, entry.Value);
        }

        foreach (IResettable resettable in GetComponentsInChildren<IResettable>(true))
        {
            resettable.ResetState();
        }

        foreach ((Rigidbody body, bool useGravity) in bodies)
        {
            body.useGravity = useGravity;
            Still(body);
        }
        foreach ((SoundSource source, bool active, AudioClip clip) in sounds)
        {
            source.ResetState(active, clip);
        }
        foreach (SoundReceiver receiver in GetComponentsInChildren<SoundReceiver>(true))
        {
            receiver.ResetState();
        }
        foreach (PathFollower path in GetComponentsInChildren<PathFollower>(true))
        {
            path.ResetPath();
        }
        foreach (BandMember member in GetComponentsInChildren<BandMember>(true))
        {
            member.ResetState();
        }
        foreach (Band band in GetComponentsInChildren<Band>(true))
        {
            band.ResetState();
        }

        Physics.SyncTransforms();
        if (player != null)
        {
            player.ShowMessage("Level reset.", 2f);
        }
    }

    void Update()
    {
        if (Time.time < nextFallCheckTime)
        {
            return;
        }
        nextFallCheckTime = Time.time + 1f;

        float floor = transform.position.y - fallDistance;
        foreach (Transform mover in movers)
        {
            if (mover == null || mover.position.y >= floor || !poses.TryGetValue(mover, out Pose pose))
            {
                continue;
            }
            if (Interact.Local != null && Interact.Local.HeldObject == mover.gameObject)
            {
                continue;
            }

            Restore(mover, pose);
            if (mover.TryGetComponent(out Rigidbody body))
            {
                Still(body);
            }
            string name = Interact.DisplayName(mover.gameObject);
            Interact.Announce(transform.position, char.ToUpper(name[0]) + name.Substring(1) + " was brought back.");
        }
    }

    static void Restore(Transform target, Pose pose)
    {
        if (target == null)
        {
            return;
        }
        if (target.parent != pose.parent)
        {
            target.SetParent(pose.parent, false);
        }
        target.localPosition = pose.localPosition;
        target.localRotation = pose.localRotation;
        if (target.gameObject.activeSelf != pose.active)
        {
            target.gameObject.SetActive(pose.active);
        }
    }

    static void Still(Rigidbody body)
    {
        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }
}
