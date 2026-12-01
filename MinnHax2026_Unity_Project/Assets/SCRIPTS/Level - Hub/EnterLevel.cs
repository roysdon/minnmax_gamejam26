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
        if (Physics.Raycast(CinemachineCameraTarget.transform.position,CinemachineCameraTarget.transform.forward, out hit, pickupRange))
        {
            int layer = hit.collider.gameObject.layer;
            if (layer == LayerMask.NameToLayer("SpaceLevel"))
            {
                Enter("Go to SPACE!", "Space_Level");
            }
            else if (layer == LayerMask.NameToLayer("TreeLevel"))
            {
                Enter("Visit the Great Tree!", "Giant_Tree_Level");
            }
        }
    }

    void Enter(string prompt, string scene)
    {
        label.text = prompt;

        if (pickupActionReference.action.triggered || takeSoundActionReference.action.triggered || playSoundActionReference.action.triggered)
        {
            SceneManager.LoadScene(scene);
        }
    }
}
