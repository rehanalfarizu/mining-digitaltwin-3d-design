using UnityEngine;

public class TruckMovement : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 100f;
    
    void Update()
    {
        // Gerak maju/mundur
        float moveInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * moveInput * speed * Time.deltaTime);
        
        // Belok kiri/kanan
        float rotateInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up * rotateInput * rotationSpeed * Time.deltaTime);
    }
}