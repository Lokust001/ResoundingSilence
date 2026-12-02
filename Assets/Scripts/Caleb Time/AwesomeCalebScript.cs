using UnityEngine;

public class AwesomeCalebScript : MonoBehaviour
{
    [SerializeField] Light pointLight;
    [SerializeField] float maxIntensity = 2f;
    [SerializeField] float maxOnTime = 5f;
    [SerializeField] float maxOffTime = 0.5f;
    [SerializeField] float minOnTime = 1f;
    [SerializeField] float minOffTime = 0.1f;

    float randomOnTime = 5f;
    float randomOffTime = 0.1f;
    bool isLightOn = true;
    float currentTime = 0;

    private void Start()
    {
        if (pointLight != null) pointLight.intensity = maxIntensity;
        else Debug.Log("bro didnt assign point light in inspector lol");

        randomOffTime = maxOffTime;
        randomOnTime = maxOnTime;
    }

   /* private void Update()
    {
       currentTime += Time.deltaTime;
       SimpleFlicker();
    }*/

    void SimpleFlicker()
    {
        if (isLightOn)
        {
            if (currentTime >= randomOnTime)
            {
                randomOffTime = Random.Range(minOffTime, maxOffTime);
                ToggleLight();
            }
        }
        else
        {
            if(currentTime >= randomOffTime)
            {
                randomOnTime = Random.Range(minOnTime, maxOnTime);
                ToggleLight();
            }
        }
    }

    void ToggleLight()
    {
        currentTime = 0;
        isLightOn = !isLightOn;
        pointLight.intensity = isLightOn ? maxIntensity : 15;
    }
}
