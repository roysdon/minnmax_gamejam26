using System.Collections;
using TMPro;
using UnityEngine;

// THE BIG FINISH
public class HubFinale : MonoBehaviour
{
    [Header("Panel")]
    public Transform panel = null;
    public TMP_Text label = null;
    public Transform buttonCap = null;
    public Collider button = null;

    [Header("Safe")]
    public Transform safe = null;
    public Animator safeDoor = null;
    public GameObject blackHole = null;
    public float tinyScale = 1.5f;
    public float hugeScale = 250f;
    public float shrinkTime = 1.5f;
    public float growTime = 9f;
    public float doorDelay = 7f;
    // Safe backs off to this gap past the panel plus this share of the door's width
    public float clearance = 2f;
    public float doorReach = 0.4f;

    [Header("Black hole")]
    public Transform[] props = new Transform[0];
    public AudioClip[] propSounds = new AudioClip[0];
    public AudioClip[] cascade = new AudioClip[0];
    public float suckDelay = 2f;
    public float suckInterval = 1.2f;
    public float suckTime = 2.5f;
    public float cascadeInterval = 0.6f;

    [Header("Ending")]
    public FireflySwarm fireflies = null;
    public Transform fireflyEnd = null;
    public float fireflyTravel = 6f;
    public TypewriterText message = null;
    public AudioSource hubMusic = null;
    public AudioSource endMusic = null;

    [Header("Sounds")]
    public AudioClip appear = null;
    public AudioClip click = null;
    public AudioClip whoosh = null;
    public AudioClip boing = null;
    public AudioClip roar = null;
    public AudioClip rumble = null;
    public AudioClip doorOpen = null;
    public AudioClip deepRumble = null;
    public AudioClip gulp = null;
    public AudioClip sparkle = null;
    public AudioClip arpeggio = null;
    public AudioClip applause = null;

    private int stage;
    private Vector3 safeStart;
    private float safeScale;
    private float frontPerScale;
    private float widthPerScale;
    private Vector3 buttonRest;

    void Awake()
    {
        if (panel != null)
        {
            panel.gameObject.SetActive(false);
        }
        if (blackHole != null)
        {
            blackHole.SetActive(false);
        }
    }

    public void Begin()
    {
        if (panel == null || stage != 0)
        {
            return;
        }
        stage = 1;
        label.text = "Minn";
        buttonRest = buttonCap.localPosition;

        safeStart = safe.position;
        safeScale = safe.localScale.x;
        Bounds b = SafeBounds();
        frontPerScale = (safeStart.z - b.min.z) / safeScale;
        widthPerScale = b.size.x / safeScale;

        panel.gameObject.SetActive(true);
        StartCoroutine(PopIn());
    }

    public void Press(Interact player)
    {
        if (stage == 1)
        {
            stage = 2;
            StartCoroutine(Minn());
        }
        else if (stage == 3)
        {
            stage = 4;
            StartCoroutine(Max());
        }
    }

    IEnumerator PopIn()
    {
        Play(appear);
        for (float t = 0f; t < 0.6f; t += Time.deltaTime)
        {
            float x = t / 0.6f;
            panel.localScale = Vector3.one * (1f + 1.7f * Mathf.Pow(x - 1f, 3f) + 0.7f * Mathf.Pow(x - 1f, 2f));
            yield return null;
        }
        panel.localScale = Vector3.one;
    }

    IEnumerator PressButton()
    {
        button.enabled = false;
        Play(click);
        buttonCap.localPosition = buttonRest + Vector3.forward * 0.05f;
        yield return new WaitForSeconds(0.2f);
        buttonCap.localPosition = buttonRest;
    }

    IEnumerator Minn()
    {
        yield return PressButton();
        AudioSource source = Play(whoosh);
        for (float t = 0f; t < shrinkTime; t += Time.deltaTime)
        {
            float x = t / shrinkTime;
            SetSafeScale(Mathf.Lerp(safeScale, tinyScale, x * x));
            if (source != null)
            {
                source.pitch = 1f + x;
            }
            yield return null;
        }
        SetSafeScale(tinyScale);
        if (source != null)
        {
            StartCoroutine(Release(source, 0f));
        }
        Play(boing);
        label.text = "Max";
        button.enabled = true;
        stage = 3;
    }

    IEnumerator Max()
    {
        yield return PressButton();
        blackHole.SetActive(true);
        Play(roar, 0.6f, 1f, growTime + 2f);
        Play(rumble, 1f, 1f, growTime + 2f);
        ScreenShake.Shake(growTime + 1f, 1.2f);
        StartCoroutine(Fade(hubMusic, 3f));

        bool doorOpened = false;
        for (float t = 0f; t < growTime; t += Time.deltaTime)
        {
            float x = t / growTime;
            float e = 1f + 2.2f * Mathf.Pow(x - 1f, 3f) + 1.2f * Mathf.Pow(x - 1f, 2f);
            SetSafeScale(Mathf.LerpUnclamped(tinyScale, hugeScale, e), true);
            if (!doorOpened && t >= doorDelay)
            {
                doorOpened = true;
                OpenDoor();
            }
            yield return null;
        }
        SetSafeScale(hugeScale, true);
        if (!doorOpened)
        {
            OpenDoor();
        }

        yield return new WaitForSeconds(suckDelay);
        StartCoroutine(Cascade());
        for (int i = 0; i < props.Length; i++)
        {
            if (props[i] == null)
            {
                continue;
            }
            Play(i < propSounds.Length ? propSounds[i] : null, 1f, 1f, 2.5f);
            StartCoroutine(Suck(props[i]));
            yield return new WaitForSeconds(suckInterval);
        }
        StartCoroutine(Suck(panel));
        yield return new WaitForSeconds(suckTime + 1f);

        // Fireflies
        Play(sparkle);
        Play(arpeggio, 1f, 0.8f, 6f);
        fireflies.transform.position = blackHole.transform.position;
        fireflies.Play();
        StartCoroutine(Drift(fireflies.transform, fireflyEnd.position, fireflyTravel));
        yield return new WaitForSeconds(2f);

        Play(applause);
        message.Show();
        yield return new WaitForSeconds(applause != null ? applause.length : 4f);
        if (endMusic != null)
        {
            endMusic.spatialBlend = 0f;
            endMusic.Play();
        }
    }

    void OpenDoor()
    {
        safeDoor.SetTrigger("OpenSafe");
        Play(doorOpen, 0.5f);
        Play(deepRumble);
    }

    void SetSafeScale(float scale, bool keepClear = false)
    {
        safe.localScale = Vector3.one * scale;
        float z = keepClear ? panel.position.z + clearance + scale * (frontPerScale + widthPerScale * doorReach) : 0f;
        safe.position = new Vector3(safeStart.x, safeStart.y, Mathf.Max(safeStart.z, z));
    }

    Bounds SafeBounds()
    {
        Renderer[] renderers = safe.GetComponentsInChildren<Renderer>();
        Bounds b = new Bounds(safe.position, Vector3.zero);
        foreach (Renderer r in renderers)
        {
            if (blackHole == null || !r.transform.IsChildOf(blackHole.transform))
            {
                b.Encapsulate(r.bounds);
            }
        }
        return b;
    }

    IEnumerator Suck(Transform target)
    {
        target.SetParent(null, true);
        Bob bob = target.GetComponent<Bob>();
        if (bob != null)
        {
            bob.enabled = false;
        }
        Spin spin = target.GetComponent<Spin>();
        if (spin != null)
        {
            spin.speed *= 6f;
        }
        Vector3 offset = target.position - blackHole.transform.position;
        Vector3 scale = target.localScale;
        for (float t = 0f; t < suckTime; t += Time.deltaTime)
        {
            float e = Mathf.Pow(t / suckTime, 2f);
            target.position = blackHole.transform.position + Quaternion.AngleAxis(e * 540f, Vector3.forward) * offset * (1f - e);
            target.localScale = scale * (1f - e);
            yield return null;
        }
        Play(gulp, 0.5f);
        target.gameObject.SetActive(false);
    }

    IEnumerator Cascade()
    {
        foreach (AudioClip clip in cascade)
        {
            Play(clip, 1f, 0.6f, 1.5f);
            yield return new WaitForSeconds(cascadeInterval);
        }
    }

    IEnumerator Drift(Transform target, Vector3 end, float time)
    {
        Vector3 start = target.position;
        target.localScale = Vector3.one * 0.2f;
        for (float t = 0f; t < time; t += Time.deltaTime)
        {
            float x = Mathf.SmoothStep(0f, 1f, t / time);
            target.position = Vector3.Lerp(start, end, x);
            target.localScale = Vector3.one * Mathf.Lerp(0.2f, 1f, x);
            yield return null;
        }
        target.position = end;
        target.localScale = Vector3.one;
    }

    IEnumerator Fade(AudioSource source, float time)
    {
        if (source == null)
        {
            yield break;
        }
        float start = source.volume;
        for (float t = 0f; t < time; t += Time.deltaTime)
        {
            source.volume = start * (1f - t / time);
            yield return null;
        }
        source.Stop();
        source.volume = start;
    }

    AudioSource Play(AudioClip clip, float pitch = 1f, float volume = 1f, float maxLength = 30f)
    {
        if (clip == null)
        {
            return null;
        }
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.pitch = pitch;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.Play();
        StartCoroutine(Release(source, Mathf.Min(maxLength, clip.length / pitch + 0.1f)));
        return source;
    }

    IEnumerator Release(AudioSource source, float after)
    {
        yield return new WaitForSeconds(after);
        if (source == null)
        {
            yield break;
        }
        float volume = source.volume;
        for (float t = 0f; t < 0.3f && source != null; t += Time.deltaTime)
        {
            source.volume = volume * (1f - t / 0.3f);
            yield return null;
        }
        if (source != null)
        {
            Destroy(source);
        }
    }
}
