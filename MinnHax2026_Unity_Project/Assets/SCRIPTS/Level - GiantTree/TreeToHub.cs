using UnityEngine;
using UnityEngine.SceneManagement;

public class TreeToHub : MonoBehaviour
{
    public float delay = 10f;

    private bool leaving;

    void Awake()
    {
        // Leave once the crown safe's door has opened
        Transform safe = transform.Find("Safe");
        HingeSwing door = safe != null ? safe.GetComponentInChildren<HingeSwing>(true) : null;
        if (door != null)
        {
            door.onOpened.AddListener(ReturnToHub);
        }
    }

    public void ReturnToHub()
    {
        if (leaving)
        {
            return;
        }
        leaving = true;
        Invoke(nameof(LoadHub), delay);
    }

    public void TakeBonsai()
    {
        CancelInvoke(nameof(LoadHub));
        LoadHub();
    }

    void LoadHub()
    {
        Progress.treehouseDone = true;
        SceneManager.LoadScene("Hub");
    }
}
