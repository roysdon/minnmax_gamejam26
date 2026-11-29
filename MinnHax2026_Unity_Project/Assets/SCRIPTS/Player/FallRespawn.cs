using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

// Respawn Player at last entrance 
public class FallRespawn : MonoBehaviour
{
    public Transform[] entrances = new Transform[0];
    public float fallDistance = 4f;
    public float fadeOut = 0.25f;
    public float fadeIn = 0.4f;

    private Vector3 lastGround;
    private bool hasGround;
    private float fadeStart = -1f;
    private bool moved;
    private Image fade;

    void Update()
    {
        Interact player = Interact.Local;
        if (player == null)
        {
            return;
        }
        CharacterController controller = player.GetComponent<CharacterController>();

        if (fadeStart >= 0f)
        {
            Fade(player, controller);
            return;
        }

        if (controller != null && controller.isGrounded)
        {
            lastGround = player.transform.position;
            hasGround = true;
        }
        else if (hasGround && player.transform.position.y < lastGround.y - fallDistance)
        {
            fadeStart = Time.time;
            moved = false;
        }
    }

    void Fade(Interact player, CharacterController controller)
    {
        float t = Time.time - fadeStart;
        if (!moved)
        {
            SetFade(Mathf.Clamp01(t / Mathf.Max(fadeOut, 0.01f)));
            if (t >= fadeOut)
            {
                MoveTo(player, controller, Nearest(lastGround));
                moved = true;
                fadeStart = Time.time;
            }
            return;
        }
        SetFade(1f - Mathf.Clamp01(t / Mathf.Max(fadeIn, 0.01f)));
        if (t >= fadeIn)
        {
            fadeStart = -1f;
        }
    }

    Transform Nearest(Vector3 point)
    {
        Transform best = null;
        float bestDistance = float.MaxValue;
        foreach (Transform entrance in entrances)
        {
            if (entrance == null) continue;
            float d = Vector3.Distance(point, entrance.position);
            if (d < bestDistance)
            {
                bestDistance = d;
                best = entrance;
            }
        }
        return best;
    }

    static void MoveTo(Interact player, CharacterController controller, Transform entrance)
    {
        if (entrance == null)
        {
            return;
        }
        if (controller != null)
        {
            controller.enabled = false;
        }
        Vector3 delta = entrance.position - player.transform.position;
        player.transform.SetPositionAndRotation(entrance.position, Quaternion.Euler(0f, entrance.eulerAngles.y, 0f));
        if (controller != null)
        {
            controller.enabled = true;
        }
        if (player.CinemachineCameraTarget != null)
        {
            CinemachineCore.OnTargetObjectWarped(player.CinemachineCameraTarget.transform, delta);
        }
    }

    void SetFade(float alpha)
    {
        if (fade == null)
        {
            var canvasGo = new GameObject("FallFade", typeof(Canvas));
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            var imageGo = new GameObject("Black", typeof(RectTransform), typeof(Image));
            imageGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rect = imageGo.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            fade = imageGo.GetComponent<Image>();
            fade.raycastTarget = false;
        }
        fade.color = new Color(0f, 0f, 0f, alpha);
        fade.enabled = alpha > 0f;
    }
}
