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
		// Bring gravity back to normal after level
		Physics.gravity = new Vector3(0f, -9.81f, 0f);
		SceneManager.LoadScene("Hub");
	}
}
