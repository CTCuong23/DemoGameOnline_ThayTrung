using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera _mainCamera;

    void LateUpdate()
    {
        if (_mainCamera == null)
            _mainCamera = Camera.main;

        if (_mainCamera != null)
            transform.forward = _mainCamera.transform.forward;
    }
}
