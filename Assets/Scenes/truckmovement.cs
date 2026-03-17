using UnityEngine;

public class TruckMovement : MonoBehaviour
{
    public float speed = 10f;

    [Header("Wheel Settings")]
    public Transform[] wheels;
    public float wheelRadius = 0.5f;
    public bool useTruckAxleAxis = true;
    public Vector3 wheelRotationAxis = Vector3.right;
    public bool invertWheelSpin = false;

    void Start()
    {
    }

    void Update()
    {
        // Fix: hapus tanda minus
        Vector3 displacement = transform.forward * speed * Time.deltaTime;
        transform.Translate(displacement, Space.World);
        RotateWheels(displacement);
    }

    void RotateWheels(Vector3 displacement)
    {
        if (wheels == null || wheels.Length == 0 || wheelRadius <= 0f) return;

        float signedDistance = Vector3.Dot(displacement, transform.forward);
        if (Mathf.Abs(signedDistance) <= Mathf.Epsilon) return;

        float circumference = 2f * Mathf.PI * wheelRadius;
        float rotationAngle = (signedDistance / circumference) * 360f;
        if (invertWheelSpin) rotationAngle = -rotationAngle;

        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i] == null) continue;

            Vector3 axisWorld = useTruckAxleAxis
                ? transform.right
                : wheels[i].TransformDirection(wheelRotationAxis.normalized);

            wheels[i].RotateAround(
                wheels[i].position,
                axisWorld,
                rotationAngle
            );
        }
    }
}