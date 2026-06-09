using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController : MonoBehaviour
{
    public Camera mainCamera;
    private float cameraMoveAmount;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        { 
            mainCamera.transform.Translate(-cameraMoveAmount * Time.deltaTime, 0, 0);

            if (mainCamera.transform.position.x <= 0f)
            {
                cameraMoveAmount = 0f;
            }
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            mainCamera.transform.Translate(cameraMoveAmount * Time.deltaTime, 0, 0);

            if (mainCamera.transform.position.x >= 14f)
            {
                cameraMoveAmount = 0f;
            }
        }
    }
}
