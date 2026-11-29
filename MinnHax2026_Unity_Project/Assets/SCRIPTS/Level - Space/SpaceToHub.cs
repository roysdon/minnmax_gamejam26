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

		SceneManager.LoadScene("Hub");
	}
}
