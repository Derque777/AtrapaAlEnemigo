using UnityEngine;

public class SpeedTest : MonoBehaviour

{
    [SerializeField] float speedTime;
    float startTime;
    [SerializeField] KeyCode KeyFunction;
    void Update()
    {
        if (Input.GetKeyDown(KeyFunction))
        {
            startTime = Time.timeScale;
            Time.timeScale = startTime * speedTime;
        }
        else if (Input.GetKeyUp(KeyFunction))
        {
            Time.timeScale = startTime;
        }
    }
}

