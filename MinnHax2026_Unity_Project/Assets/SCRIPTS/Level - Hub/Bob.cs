using UnityEngine;

public class Bob : MonoBehaviour
{
    public float height = 0.4f;
    public float speed = 0.5f;

    private float baseY;
    private float phase;

    void Start()
    {
        baseY = transform.localPosition.y;
        phase = Random.value * Mathf.PI * 2f;
    }

    void Update()
    {
        Vector3 p = transform.localPosition;
        p.y = baseY + Mathf.Sin(Time.time * speed * Mathf.PI * 2f + phase) * height;
        transform.localPosition = p;
    }
}
