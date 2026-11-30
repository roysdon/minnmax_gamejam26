using UnityEngine;
using TMPro;

public class ShipPartNote : MonoBehaviour
{

    public GameObject CinemachineCameraTarget;
    public float pickupRange = 2.0f;
    public TMP_Text note;


    void Update()
    {

        RaycastHit hit;
        if (Physics.Raycast(CinemachineCameraTarget.transform.position,CinemachineCameraTarget.transform.forward, out hit, pickupRange) && hit.collider.gameObject.layer == LayerMask.NameToLayer("ShipParts"))
        {
            note.text = "(Too heavy to lift. Maybe there's another way?')";
        }
        /*else if (Physics.Raycast(CinemachineCameraTarget.transform.position,CinemachineCameraTarget.transform.forward, out hit, pickupRange) && hit.collider.gameObject.layer == LayerMask.NameToLayer("Pushable"))
        {
            note.text = "[E] to Pick Up";
        }*/
        else
        {
            note.text = "";
        }
    }
}
