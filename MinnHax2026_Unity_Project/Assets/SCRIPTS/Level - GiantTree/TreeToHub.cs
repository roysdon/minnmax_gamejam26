using UnityEngine;
using UnityEngine.SceneManagement;

public class TreeToHub : MonoBehaviour
{
    public float delay = 10f;

    private bool leaving;

    public void ReturnToHub()
    {
        if (leaving)
        {
            return;
        }
        leaving = true;
        Invoke(nameof(LoadHub), delay);
    }

    void LoadHub()
    {
        Progress.treehouseDone = true;
        SceneManager.LoadScene("Hub");
    }
}
