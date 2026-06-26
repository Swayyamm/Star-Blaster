using System.Collections;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    [SerializeField] float shakeDuration = 0.5f;
    [SerializeField] float shakeMagnitude = 0.1f;
    

    Vector3 initialPostion;

    void Start()
    {
        initialPostion = transform.position;    
    }
    public void Play()
    {
        StartCoroutine(CameraShake());
    }
    IEnumerator CameraShake()
    {
        float TimeEplased = 0f;
        while(TimeEplased<shakeDuration)
        {
            TimeEplased += Time.deltaTime;
            transform.position=initialPostion+(Vector3)Random.insideUnitCircle*shakeMagnitude;
            yield return new WaitForEndOfFrame();
        }
        transform.position = initialPostion;
    }
}
