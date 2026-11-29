using UnityEngine;

public class SpinSky : MonoBehaviour
{

    void Update()
    {
        
        float spin = Mathf.Repeat(Time.time, 360f);
        RenderSettings.skybox.SetFloat("_Rotation", spin);
    }
}