using UnityEngine;

[DefaultExecutionOrder(10000)]
public class ScreenShake : MonoBehaviour
{
    public float angle = 0.6f;
    public float distance = 0.03f;
    public float frequency = 14f;
    public float easeIn = 0.3f;
    public float easeOut = 1.5f;

    private static ScreenShake instance;
    private float startTime;
    private float endTime = -1f;
    private float strength = 1f;

    public static void Shake(float duration, float strength = 1f)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            return;
        }
        if (instance == null || instance.gameObject != cam.gameObject)
        {
            instance = cam.GetComponent<ScreenShake>();
            if (instance == null)
            {
                instance = cam.gameObject.AddComponent<ScreenShake>();
            }
        }
        instance.startTime = Time.time;
        instance.endTime = Time.time + duration;
        instance.strength = strength;
    }

    public static void Stop()
    {
        if (instance != null)
        {
            instance.endTime = -1f;
        }
    }

    void LateUpdate()
    {
        if (endTime < 0f || Time.time >= endTime)
        {
            return;
        }
        float rise = Mathf.Clamp01((Time.time - startTime) / Mathf.Max(easeIn, 0.01f));
        float fall = Mathf.Clamp01((endTime - Time.time) / Mathf.Max(easeOut, 0.01f));
        float amount = strength * rise * fall * fall;

        float t = Time.time * frequency;
        Vector3 offset = new Vector3(Noise(t, 0f), Noise(t, 17f), Noise(t, 41f)) * distance * amount;
        Vector3 euler = new Vector3(Noise(t, 73f), Noise(t, 101f), Noise(t, 131f) * 0.5f) * angle * amount;
        transform.position += transform.rotation * offset;
        transform.rotation *= Quaternion.Euler(euler);
    }

    static float Noise(float t, float seed)
    {
        return Mathf.PerlinNoise(t, seed) * 2f - 1f;
    }
}
