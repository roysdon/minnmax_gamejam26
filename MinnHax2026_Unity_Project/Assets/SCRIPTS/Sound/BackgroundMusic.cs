using UnityEngine;

// Looping background music that fades out for good once the player reaches an area (ex. the band level)
[RequireComponent(typeof(AudioSource))]
public class BackgroundMusic : MonoBehaviour
{
    public Transform fadeOutArea = null;
    public float areaRadius = 10f;
    public float areaHeight = 3f;
    public float fadeTime = 4f;

    private AudioSource music;
    private float baseVolume;
    private bool fading;

    void Awake()
    {
        music = GetComponent<AudioSource>();
        baseVolume = music.volume;
    }

    void Update()
    {
        if (!fading)
        {
            fading = PlayerInArea();
            return;
        }

        music.volume = Mathf.MoveTowards(music.volume, 0f, baseVolume * Time.deltaTime / Mathf.Max(fadeTime, 0.01f));
        if (music.volume <= 0f)
        {
            music.Stop();
            enabled = false;
        }
    }

    bool PlayerInArea()
    {
        if (fadeOutArea == null || Interact.Local == null)
        {
            return false;
        }
        Vector3 offset = Interact.Local.transform.position - fadeOutArea.position;
        return Mathf.Abs(offset.y) <= areaHeight && new Vector2(offset.x, offset.z).magnitude <= areaRadius;
    }
}
