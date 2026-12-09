using UnityEngine;
using UnityEngine.InputSystem;

public class Camscripts : MonoBehaviour
{
    public Camera mainCamera;
    public Camera Camera2;

    void Start()
    {
        mainCamera.enabled = true;
        Camera2.enabled = false;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            mainCamera.enabled = true;
            Camera2.enabled = false;
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            mainCamera.enabled = false;
            Camera2.enabled = true;
        }
    }
}