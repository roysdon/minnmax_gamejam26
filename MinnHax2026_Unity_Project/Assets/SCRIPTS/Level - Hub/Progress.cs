using UnityEngine;

public class Progress : MonoBehaviour
{

    public static bool spaceDone = false;
    public static bool treehouseDone = false;

    public Animator bigSafeAnimator;
    public AudioSource safeRoomSource;

    public GameObject spaceSafe;
    public GameObject spacePrize;
    public GameObject treehouseSafe;
    public GameObject treehousePrize;

    public HubFinale finale;



    void Start()
    {
        
        if (spaceDone == false)
        {
            spaceSafe.SetActive(true);
        }
        else if (spaceDone == true)
        {
            spacePrize.SetActive(true);
        }

        if (treehouseDone == false)
        {
            treehouseSafe.SetActive(true);
        }
        else if (treehouseDone == true)
        {
            treehousePrize.SetActive(true);
        }
        
        if (spaceDone == true && treehouseDone == true)
        {
            if (finale != null)
            {
                finale.Begin();
            }
            else
            {
                bigSafeAnimator.SetTrigger("OpenSafe");
                safeRoomSource.Play();
            }
        }
    }
}
