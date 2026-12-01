using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// The player's pickup, use and sound controls.
public class Interact : MonoBehaviour
{
    [Header("Pickup")]
    public Transform holdArea;
    private GameObject heldObj;
    private Rigidbody heldObjRB;
	public InputActionReference pickupActionReference;
    public GameObject CinemachineCameraTarget;
    public float pickupRange = 3.0f;
    public float aimRadius = 0.3f;
    public float move = 180.0f;
    public float damp = 10.0f;

    [Header("Interact w/ Sound")]
    public bool canCaptureSounds = true;
    public bool canPlaySounds = true;
    public InputActionReference takeSoundActionReference;
    public InputActionReference playSoundActionReference;
    public InputActionReference nextSoundActionReference;
    public Transform holdArea2;
    public AudioSource playerAudioSource;
    [SerializeField] private List<AudioClip> recordedSounds = new List<AudioClip>();
    [SerializeField] private int selectedSoundIndex = -1;
    private GameObject heldWaveform;
    [SerializeField] private TMP_Text soundListText = null;

    public TMP_Text messageText = null;
    private float messageHideTime;

    public TMP_Text promptText = null;

    private AudioClip SelectedSound => selectedSoundIndex >= 0 ? recordedSounds[selectedSoundIndex] : null;

    public static Interact Local { get; private set; }

    [Header("Sound Puzzle Progress")]
    public float clearDistance = 1.5f;
    public AudioClip puzzleCompleteSound = null;

    void Awake()
    {
        Local = this;
    }

    void Start()
    {
        UpdateSoundListText();
    }

    void Update()
    {
        Interactable lookedAt = null;
        GameObject pickupTarget = null;
        if (FindAimHit(out RaycastHit aimHit))
        {
            lookedAt = aimHit.transform.GetComponentInParent<Interactable>();
            if (aimHit.transform.CompareTag("Pickup"))
            {
                pickupTarget = aimHit.transform.gameObject;
            }
        }
        UpdatePromptText(lookedAt, pickupTarget);

        if (pickupActionReference.action.triggered)
        {
            if (heldObj != null)
            {
                DropObject();
            }
            else if (lookedAt != null)
            {
                lookedAt.Use(this);
            }
            else if (pickupTarget != null)
            {
                PickupObject(pickupTarget);
            }
        }

        if (canCaptureSounds && takeSoundActionReference.action.triggered)
        {
            RaycastHit hit;
            if (Physics.Raycast(CinemachineCameraTarget.transform.position,CinemachineCameraTarget.transform.forward, out hit, pickupRange) && hit.transform.TryGetComponent(out SoundSource source))
            {
                if (source.IsBlocked)
                {
                    ShowMessage("That sound is blocked.", 2.0f);
                }
                else if (source.CanBeCaptured)
                {
                    TakeSound(source);
                }
            }
        }

        if (canPlaySounds && playSoundActionReference.action.triggered)
        {
            PlaySound();
        }

        if (canPlaySounds && nextSoundActionReference.action.triggered)
        {
            CycleSound(true);
        }

        if (heldWaveform != null)
        {
            AdjustPic();
        }

        if (messageText != null && Time.time >= messageHideTime)
        {
            messageText.text = "";
        }
    }

    bool FindAimHit(out RaycastHit hit)
    {
        Transform eye = CinemachineCameraTarget.transform;
        return Physics.SphereCast(eye.position, aimRadius, eye.forward, out hit, pickupRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
    }

    void UpdatePromptText(Interactable lookedAt, GameObject pickupTarget)
    {
        if (promptText == null)
        {
            return;
        }

        string prompt = "";
        if (heldObj != null)
        {
            prompt = "[E] Put down " + DisplayName(heldObj);
        }
        else if (lookedAt != null)
        {
            prompt = lookedAt.prompt;
        }
        else if (pickupTarget != null)
        {
            prompt = "[E] Pick up " + DisplayName(pickupTarget);
        }

        if (promptText.text != prompt)
        {
            promptText.text = prompt;
        }
    }

    // "the owl": the Pickupable's display name, or "the " + the object's name
    public static string DisplayName(GameObject target)
    {
        if (target.TryGetComponent(out Pickupable pickupable) && !string.IsNullOrEmpty(pickupable.displayName))
        {
            return pickupable.displayName;
        }
        return "the " + target.name.Replace("NPC_", "").Replace("_", " ").ToLower();
    }

    public void DropHeld()
    {
        if (heldObj != null)
        {
            DropObject();
        }
    }

    public GameObject HeldObject => heldObj;

    void FixedUpdate()
    {
        if (heldObj != null)
        {
            AdjustItem();
        }
    }

    void AdjustItem()
    {
        if(Vector3.Distance(heldObj.transform.position, holdArea.position) > 0.1f)
        {
            Vector3 moveDirection = (holdArea.position - heldObj.transform.position);
            Vector3 adjustForce = (moveDirection * move) - (heldObjRB.linearVelocity * damp);
            heldObjRB.AddForce(adjustForce, ForceMode.Force);
        }
    }

    void PickupObject(GameObject pickObj)
    {
        if (pickObj.GetComponent<Rigidbody>())
        {
            heldObjRB = pickObj.GetComponent<Rigidbody>();
            heldObjRB.useGravity = false;
            heldObjRB.linearDamping = 5.0f;
            heldObjRB.transform.parent = holdArea;
            heldObj = pickObj;

            if (heldObj.TryGetComponent(out Pickupable pickupable))
            {
                pickupable.PickedUp();
            }
        }
    }

    void DropObject()
    {
        heldObjRB.useGravity = true;
        heldObjRB.linearDamping = 0;
        heldObjRB.transform.parent = null;

        if (heldObj.TryGetComponent(out Pickupable pickupable))
        {
            pickupable.Dropped();
        }

        heldObj = null;
    }

    void AdjustPic()
    {
        heldWaveform.transform.SetParent(holdArea2.transform);
    }

    void TakeSound(SoundSource newSound)
    {
        if (newSound.Clip == null)
        {
            Debug.LogWarning(newSound.name + " has a SoundSource but its AudioSource has no clip", newSound);
            return;
        }

        if (heldWaveform != null)
        {
            Destroy(heldWaveform);
        }

        if (newSound.heldSoundGraphic != null)
        {
            heldWaveform = Instantiate(newSound.heldSoundGraphic, holdArea2.position, holdArea2.rotation);
        }

        if (!recordedSounds.Contains(newSound.Clip))
        {
            recordedSounds.Add(newSound.Clip);
        }

        SelectSound(recordedSounds.IndexOf(newSound.Clip));
        newSound.Capture();
    }

    void CycleSound(bool forward)
    {
        if (recordedSounds.Count == 0)
        {
            return;
        }

        int step = forward ? 1 : -1;
        SelectSound((selectedSoundIndex + step + recordedSounds.Count) % recordedSounds.Count);
    }

    void SelectSound(int index)
    {
        if (index < 0 || index >= recordedSounds.Count)
        {
            return;
        }

        selectedSoundIndex = index;
        UpdateSoundListText();
    }

    void UpdateSoundListText()
    {
        if (soundListText == null)
        {
            return;
        }

        string text = "";
        for (int i = 0; i < recordedSounds.Count; i++)
        {
            string soundName = recordedSounds[i] != null ? recordedSounds[i].name : "<missing sound>";

            if (i == selectedSoundIndex)
            {
                text += "<b>> " + soundName + "</b>\n";
            }
            else
            {
                text += soundName + "\n";
            }
        }

        soundListText.text = text;
    }

    public void PlayPuzzleComplete()
    {
        if (puzzleCompleteSound != null && playerAudioSource != null)
        {
            playerAudioSource.PlayOneShot(puzzleCompleteSound);
        }
    }

    public static void Announce(Vector3 from, string message, float range = 12f)
    {
        if (Local != null && message.Length > 0 && Vector3.Distance(Local.transform.position, from) <= range)
        {
            Local.ShowMessage(message, 3f);
        }
    }

    public void ShowMessage(string message, float duration)
    {
        if (messageText == null)
        {
            Debug.Log(message);
            return;
        }

        messageText.text = message;
        messageHideTime = Time.time + duration;
    }

    void PlaySound()
    {
        if (SelectedSound != null)
        {
            playerAudioSource.Stop();
            playerAudioSource.clip = SelectedSound;
            playerAudioSource.Play();

            SoundReceiver receiver = FindReceiverInRange(SelectedSound);
            if (receiver != null)
            {
                receiver.Solve();
                Destroy(heldWaveform);
            }
        }
    }

    SoundReceiver FindReceiverInRange(AudioClip clip)
    {
        foreach (Collider nearby in Physics.OverlapSphere(holdArea2.position, clearDistance))
        {
            SoundReceiver receiver = nearby.GetComponentInParent<SoundReceiver>();
            if (receiver != null && receiver.Accepts(clip))
            {
                return receiver;
            }
        }
        return null;
    }
}
