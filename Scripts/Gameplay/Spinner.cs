using UnityEngine;
using UnityEngine.PlayerLoop;

public class Spinner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public float speed_X = 0f;
    public float speed_Y = 0f;
    public float speed_Z = 0f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(speed_X * Time.deltaTime, speed_Y * Time.deltaTime, speed_Z * Time.deltaTime);
    }
}
