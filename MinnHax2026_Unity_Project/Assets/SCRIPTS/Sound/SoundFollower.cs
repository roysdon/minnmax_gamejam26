using UnityEngine;

// An animal that walks toward a lure sound or an attractor it can sense.
public class SoundFollower : MonoBehaviour
{
    public AudioClip lure = null;

    public Transform attractor = null;

    public float hearingRadius = 6f;
    public float stopDistance = 1.3f;
    public float speed = 1.5f;

    public float turnSpeed = 360f;
    public float facingYawOffset = 0f;

    public SoundSource blockedBy = null;
    public float blockRadius = 6f;

    public string blockedMessage = "";
    private float nextBlockedMessageTime;

    public Transform leash = null;
    public float leashRadius = 6f;

    void Update()
    {
        Transform target = null;
        if (attractor != null)
        {
            if (attractor.gameObject.activeInHierarchy && Vector3.Distance(transform.position, attractor.position) <= hearingRadius)
            {
                target = attractor;
            }
        }
        else if (lure != null)
        {
            SoundSource source = SoundSource.FindNearestAudible(transform.position, hearingRadius, lure, gameObject);
            target = source != null ? source.transform : null;
        }
        if (target == null)
        {
            return;
        }

        if (blockedBy != null && blockedBy.IsAudibleNear(transform.position, blockRadius))
        {
            if (blockedMessage.Length > 0 && Time.time >= nextBlockedMessageTime)
            {
                nextBlockedMessageTime = Time.time + 4f;
                Interact.Announce(transform.position, blockedMessage);
            }
            return;
        }

        Vector3 goal = target.position;
        goal.y = transform.position.y;
        Vector3 toGoal = goal - transform.position;
        if (toGoal.sqrMagnitude > 0.0001f)
        {
            Quaternion facing = Quaternion.LookRotation(toGoal) * Quaternion.Euler(0f, facingYawOffset, 0f);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * Time.deltaTime);
        }
        if (toGoal.magnitude <= stopDistance)
        {
            return;
        }

        Vector3 next = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);
        if (leash != null)
        {
            Vector3 offset = next - leash.position;
            offset.y = 0f;
            if (offset.magnitude > leashRadius)
            {
                Vector3 clamped = leash.position + offset.normalized * leashRadius;
                next = new Vector3(clamped.x, next.y, clamped.z);
            }
        }

        transform.position = next;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, hearingRadius);
        if (leash != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(leash.position, leashRadius);
        }
    }
}
