using UnityEngine;
using TMPro;

public class CluesFinished : MonoBehaviour
{

    public TMP_Text line;
    public GameObject pulse;


    void Update()
    {
        
        if (pulse.activeInHierarchy == false)
        {
            line.fontStyle = FontStyles.Strikethrough;
        }
    }
}
