using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class CameraSwitch : MonoBehaviour
{
    public GameObject camera1;
    public GameObject camera2;

    private float rotationZ = 0f;

    private void Update()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            Cam1();
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            Cam2();
        }
    }
    void Cam1()
    {
        camera1.SetActive(true);
        camera2.SetActive(false);
    }

    void Cam2()
    {
        camera1.SetActive(false);
        camera2.SetActive(true);
    }
}

