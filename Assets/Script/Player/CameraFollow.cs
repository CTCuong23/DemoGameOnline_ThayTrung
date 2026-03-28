using Unity.Cinemachine;
using UnityEngine.InputSystem;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public void AssignCamera(Transform target)
    {
        GetComponent<CinemachineCamera>().Target.TrackingTarget = target;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        var orbital = GetComponent<CinemachineOrbitalFollow>();
        if (orbital == null) return;

        float scrollValue = Mouse.current.scroll.y.ReadValue();
        if (scrollValue != 0f)
        {
            orbital.Radius -= scrollValue / 120f;
            orbital.Radius = Mathf.Clamp(orbital.Radius, min: 2f, max: 12f);
        }

        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
           
            orbital.HorizontalAxis.Value += mouseDelta.x * Time.deltaTime * 5f; 
            orbital.VerticalAxis.Value -= mouseDelta.y * Time.deltaTime * 5f;
        }
    }
}