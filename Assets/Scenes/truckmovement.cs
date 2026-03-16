using UnityEngine;

public class TruckMovement : MonoBehaviour
{
    public float speed = 10f;

    void Start()
    {
        // Rotate truck 180 agar menghadap arah yang benar
        transform.Rotate(0, 0, 0);
    }

    void Update()
    {
        transform.Translate(-transform.forward * speed * Time.deltaTime, Space.World);
    }
}