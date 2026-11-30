using UnityEngine;
using StarterAssets;

public class RocketJump : MonoBehaviour
{

	public GameObject player;



	public void JumpBuff()
	{

		FirstPersonController firstPersonController = player.GetComponent<FirstPersonController>();
        firstPersonController.JumpHeight = 15f;
		gameObject.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
	}

	public void JumpDebuff()
	{

		FirstPersonController firstPersonController = player.GetComponent<FirstPersonController>();
        firstPersonController.JumpHeight = 2.25f;
	}
}
