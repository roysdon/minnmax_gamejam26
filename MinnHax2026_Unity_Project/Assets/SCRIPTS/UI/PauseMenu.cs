using System.Collections.Generic;
using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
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
    public Button quitButton = null;

    [Header("Return to Hub")]
    public Button hubButton = null;
    public GameObject confirmPanel = null;
    public Button confirmYes = null;
    public Button confirmNo = null;
    public string hubScene = "Hub";

    [Header("Credits")]
    public Button creditsButton = null;
    public GameObject creditsPanel = null;
    public TMP_Text creditsText = null;
    public Button creditsBack = null;
    public TextAsset creditsFile = null;
    public List<string> madeBy = new List<string> { "honeybadgermd", "richpb", "Rushamon", "TheFarmerJosh", "wren"};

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
        if (confirmPanel != null)
        {
            confirmPanel.SetActive(false);
        }
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false);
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
        if (quitButton != null) quitButton.onClick.AddListener(Quit);

        if (hubButton != null)
        {
            // Already in the hub
            hubButton.gameObject.SetActive(SceneManager.GetActiveScene().name != hubScene);
            hubButton.onClick.AddListener(() => ShowConfirm(true));
        }
        if (confirmYes != null) confirmYes.onClick.AddListener(ReturnToHub);
        if (confirmNo != null) confirmNo.onClick.AddListener(() => ShowConfirm(false));

        if (creditsButton != null) creditsButton.onClick.AddListener(() => ShowCredits(true));
        if (creditsBack != null) creditsBack.onClick.AddListener(() => ShowCredits(false));
        if (creditsText != null)
        {
            // Centered heading and names (1.5x and 2x), then the asset list at normal size, left-aligned
            creditsText.text = "<align=center><size=150%><b>Made By</b></size>\n<size=200%>" + string.Join("\n", madeBy) + "</size></align>\n\n"
                + (creditsFile != null ? creditsFile.text : "");
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (creditsPanel != null && creditsPanel.activeSelf) ShowCredits(false);
            else if (confirmPanel != null && confirmPanel.activeSelf) ShowConfirm(false);
            else if (IsPaused) Resume();
            else Pause();
        }
    }

    void ShowCredits(bool show)
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(show);
        }
    }

    void ShowConfirm(bool show)
    {
        if (confirmPanel != null)
        {
            confirmPanel.SetActive(show);
        }
    }

    void ReturnToHub()
    {
        PlayerPrefs.Save();
        IsPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Physics.gravity = new Vector3(0f, -9.81f, 0f);
        SceneManager.LoadScene(hubScene);
    }

    void Quit()
    {
        PlayerPrefs.Save();
        Application.Quit();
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
        ShowConfirm(false);
        ShowCredits(false);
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
