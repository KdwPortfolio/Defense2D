using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public enum Direction
{
    None, Left, Right
}

public class CameraController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Direction direction = Direction.None;

    public Camera mainCamera;
    private float cameraMoveAmount;

    private bool isPressed;

    public void OnPointerDown(PointerEventData eventData)
    {
        cameraMoveAmount = 3f;
        isPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }

    void Update()
    {
        if (isPressed == true)
        { 
            mainCamera.transform.Translate(direction == Direction.Left ? -cameraMoveAmount * Time.deltaTime : cameraMoveAmount * Time.deltaTime, 0, 0);

            if (mainCamera.transform.position.x <= 0f || mainCamera.transform.position.x >= 14f)
            {
                cameraMoveAmount = 0f;
            }
        }
    }
}
