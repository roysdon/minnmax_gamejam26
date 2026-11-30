using UnityEngine;
using UnityEngine.SceneManagement;

public class SpaceToHub : MonoBehaviour
{

	public void ReturnToHub()
	{
		Invoke(nameof(LoadHub), 6f);
	}

	public void LoadHub()
	{

		Progress.spaceDone = true;
		SceneManager.LoadScene("Hub");
	}
}
