using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportToHub : MonoBehaviour
{

	public GameObject playerAvatar;



	void Update()
	{

		if (playerAvatar.transform.position.y < -35f)
		{
			SceneManager.LoadScene("Hub");
		}
	}
}
