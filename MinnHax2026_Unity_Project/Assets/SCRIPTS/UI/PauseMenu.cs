using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Set volume and mouse sensitivity
public class PauseMenu : MonoBehaviour
{
    public GameObject menu = null;
    public Slider lookSlider = null;
    public TMP_Text lookValue = null;
    public Slider volumeSlider = null;
    public TMP_Text volumeValue = null;
    public Button resumeButton = null;

    public float baseLookSpeed = 2f;

    const string LookKey = "LookSensitivity";
    const string VolumeKey = "MasterVolume";

    public bool IsPaused { get; private set; }

    private FirstPersonController controller;
    private Interact interact;
    private StarterAssetsInputs inputs;

    void Awake()
    {
        EventSystem own = GetComponentInChildren<EventSystem>(true);
        if (own != null && EventSystem.current != null && EventSystem.current != own)
        {
            Destroy(own.gameObject);
        }
        if (menu != null)
        {
            menu.SetActive(false);
        }
    }

    void Start()
    {
        controller = FindAnyObjectByType<FirstPersonController>();
        interact = FindAnyObjectByType<Interact>();
        inputs = FindAnyObjectByType<StarterAssetsInputs>();

        lookSlider.minValue = 0.5f;
        lookSlider.maxValue = 2f;
        lookSlider.value = PlayerPrefs.GetFloat(LookKey, 1f);
        lookSlider.onValueChanged.AddListener(SetLook);
        SetLook(lookSlider.value);

        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.value = PlayerPrefs.GetFloat(VolumeKey, 1f);
        volumeSlider.onValueChanged.AddListener(SetVolume);
        SetVolume(volumeSlider.value);

        resumeButton.onClick.AddListener(Resume);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (IsPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        IsPaused = true;
        menu.SetActive(true);
        Time.timeScale = 0f;
        SetPlayerControl(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        IsPaused = false;
        menu.SetActive(false);
        Time.timeScale = 1f;
        SetPlayerControl(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PlayerPrefs.Save();
    }

    void SetPlayerControl(bool on)
    {
        if (controller != null) controller.enabled = on;
        if (interact != null) interact.enabled = on;
        if (inputs != null)
        {
            inputs.cursorLocked = on;
            inputs.look = Vector2.zero;
            inputs.move = Vector2.zero;
        }
    }

    void SetLook(float sensitivity)
    {
        PlayerPrefs.SetFloat(LookKey, sensitivity);
        if (controller != null) controller.RotationSpeed = baseLookSpeed * sensitivity;
        if (lookValue != null) lookValue.text = Mathf.RoundToInt(sensitivity * 100f) + "%";
    }

    void SetVolume(float volume)
    {
        PlayerPrefs.SetFloat(VolumeKey, volume);
        AudioListener.volume = volume;
        if (volumeValue != null) volumeValue.text = Mathf.RoundToInt(volume * 100f) + "%";
    }

    void OnDestroy()
    {
        if (IsPaused)
        {
            Time.timeScale = 1f;
        }
    }
}
