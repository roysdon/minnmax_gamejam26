using UnityEngine;
using TMPro;

public class ShipPartNote : MonoBehaviour
{

    public GameObject CinemachineCameraTarget; //used by sound interactions as well
    public float pickupRange = 2.0f; //used by sound interactions as well
    public TMP_Text note;


    void Update()
    {

        RaycastHit hit;
        if (Physics.Raycast(CinemachineCameraTarget.transform.position,CinemachineCameraTarget.transform.forward, out hit, pickupRange) && hit.collider.gameObject.layer == LayerMask.NameToLayer("ShipParts"))
        {
            note.text = "(Too heavy. Maybe there's another way?')";
        }
        else
        {
            note.text = "";
        }
    }
}
