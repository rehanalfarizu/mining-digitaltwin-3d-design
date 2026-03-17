using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class CameraOrbit : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 5, -10);

    [Header("Orbit Settings")]
    public float orbitSpeed = 5f;
    public float zoomSpeed = 2f;
    public float minZoom = 5f;
    public float maxZoom = 50f;

    [Header("Vertical Limit")]
    public float minVertical = -30f;
    public float maxVertical = 80f;

    private float currentX = 0f;
    private float currentY = 20f;
    private float currentZoom = 50f;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        // Drag touch untuk orbit kamera
        if (Touch.activeTouches.Count == 1)
        {
            var touch = Touch.activeTouches[0];
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                Vector2 delta = touch.delta;
                currentX += delta.x * orbitSpeed * 0.02f;
                currentY -= delta.y * orbitSpeed * 0.02f;
                currentY = Mathf.Clamp(currentY, minVertical, maxVertical);
            }
        }
        // Pinch untuk zoom
        else if (Touch.activeTouches.Count >= 2)
        {
            var touch0 = Touch.activeTouches[0];
            var touch1 = Touch.activeTouches[1];

            Vector2 prev0 = touch0.screenPosition - touch0.delta;
            Vector2 prev1 = touch1.screenPosition - touch1.delta;

            float prevDistance = Vector2.Distance(prev0, prev1);
            float currentDistance = Vector2.Distance(touch0.screenPosition, touch1.screenPosition);

            float pinchDelta = currentDistance - prevDistance;
            currentZoom -= pinchDelta * zoomSpeed * 0.01f;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        }

        // Dukungan mouse untuk editor/PC
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.isPressed)
            {
                Vector2 delta = Mouse.current.delta.ReadValue();
                currentX += delta.x * orbitSpeed * 0.02f;
                currentY -= delta.y * orbitSpeed * 0.02f;
                currentY = Mathf.Clamp(currentY, minVertical, maxVertical);
            }

            float scroll = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0f)
            {
                currentZoom -= scroll * zoomSpeed * 0.07f;
                currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            }
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Hitung posisi kamera
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 position = target.position - (rotation * Vector3.forward * currentZoom);
        position.y = Mathf.Max(position.y, target.position.y + 1f);

        transform.position = position;
        transform.LookAt(target.position + Vector3.up * 2f);
    }
}