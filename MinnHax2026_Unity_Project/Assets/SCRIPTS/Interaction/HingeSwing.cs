using UnityEngine;
using UnityEngine.Events;

// Swings an object around a pivot
public class HingeSwing : MonoBehaviour
{
    public Vector3 openRotation = Vector3.zero;
    public float duration = 2.5f;
    public float openDelay = 0f;

    public UnityEvent onOpened = new UnityEvent();

    private Quaternion closedRotation;
    private float progress = -1f;
    private float openAt = -1f;

    void Awake()
    {
        closedRotation = transform.localRotation;
    }

    public void Open()
    {
        if (progress < 0f && openAt < 0f)
        {
            openAt = Time.time + openDelay;
        }
    }

    public void ResetSwing()
    {
        progress = -1f;
        openAt = -1f;
        transform.localRotation = closedRotation;
    }

    void Update()
    {
        if (openAt >= 0f && Time.time >= openAt)
        {
            openAt = -1f;
            progress = 0f;
        }
        if (progress < 0f || progress >= 1f)
        {
            return;
        }
        progress = Mathf.Min(1f, progress + Time.deltaTime / Mathf.Max(duration, 0.01f));
        float eased = Mathf.SmoothStep(0f, 1f, progress);
        transform.localRotation = Quaternion.Slerp(closedRotation, Quaternion.Euler(openRotation), eased);
        if (progress >= 1f)
        {
            onOpened.Invoke();
        }
    }
}
