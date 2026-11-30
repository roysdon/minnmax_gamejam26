using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class EnterLevel : MonoBehaviour
{

    public InputActionReference pickupActionReference;
    public InputActionReference takeSoundActionReference;
    public InputActionReference playSoundActionReference;

    public GameObject CinemachineCameraTarget;
    public float pickupRange = 3.0f;
    public TMP_Text label;



    void Update()
    {

        RaycastHit hit;
        if (Physics.Raycast(CinemachineCameraTarget.transform.position,CinemachineCameraTarget.transform.forward, out hit, pickupRange) && hit.collider.gameObject.layer == LayerMask.NameToLayer("SpaceLevel"))
        {
            label.text = "Go to SPACE!";

            if (pickupActionReference.action.triggered || takeSoundActionReference.action.triggered || playSoundActionReference.action.triggered)
            {
                SceneManager.LoadScene("Space_Level");
            }
        }
    }
}
