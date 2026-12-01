using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class TypewriterText : MonoBehaviour
{
    public float letterInterval = 0.08f;
    public float letterFade = 0.5f;
    public bool faceCamera = true;

    public bool IsShowing { get; private set; }

    private TMP_Text text;
    private float startTime;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
        Hide();
    }

    public void Show()
    {
        IsShowing = true;
        revealed = false;
        startTime = Time.time;
        text.enabled = true;
        ApplyAlpha();
    }

    public void Hide()
    {
        IsShowing = false;
        if (text != null)
        {
            text.enabled = false;
        }
    }

    void LateUpdate()
    {
        if (!IsShowing)
        {
            return;
        }
        if (faceCamera && Camera.main != null)
        {
            Vector3 away = transform.position - Camera.main.transform.position;
            away.y = 0f;
            if (away.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(away);
            }
        }
        if (!revealed)
        {
            ApplyAlpha();
        }
    }

    private bool revealed;

    void ApplyAlpha()
    {
        text.ForceMeshUpdate();
        TMP_TextInfo info = text.textInfo;
        float elapsed = Time.time - startTime;
        int shown = 0;
        revealed = true;
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo c = info.characterInfo[i];
            if (!c.isVisible)
            {
                continue;
            }
            float a = Mathf.Clamp01((elapsed - shown * letterInterval) / Mathf.Max(letterFade, 0.01f));
            shown++;
            if (a < 1f)
            {
                revealed = false;
            }
            Color32[] colors = info.meshInfo[c.materialReferenceIndex].colors32;
            byte alpha = (byte)(a * c.color.a);
            for (int v = 0; v < 4; v++)
            {
                colors[c.vertexIndex + v].a = alpha;
            }
        }
        text.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
    }
}
