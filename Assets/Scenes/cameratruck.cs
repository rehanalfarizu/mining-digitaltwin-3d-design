using UnityEngine;

public class cameratruck : MonoBehaviour
{
    public Transform target;
    // Offset Z diubah menjadi positif agar kamera berada di bagian bak (belakang) truk
    public Vector3 offset = new Vector3(0, 15f, 30f);
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("Target belum di-assign di script cameratruck!");
            return;
        }

        // Menghitung posisi yang diinginkan dengan offset yang mengikuti rotasi truck
        Vector3 desiredPosition = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(
            transform.position, 
            desiredPosition, 
            smoothSpeed * Time.deltaTime
        );

        // Selalu lihat ke truck
        transform.LookAt(target.position);
    }
}