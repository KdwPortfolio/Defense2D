
using UnityEngine;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Image[] LeftRightImg;

    private Color ogColor;

    private float cameraMoveAmount = 3f;

    void Start()
    {
        ogColor = LeftRightImg[0].color;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            LeftRightImg[0].color = new Color(0, 1, 0, 0.5f);
        }
        else if (Input.GetKey(KeyCode.A) && mainCamera.transform.position.x > 0f)
        { 
            mainCamera.transform.Translate(-cameraMoveAmount * Time.deltaTime, 0, 0);
        }
        else if (Input.GetKeyUp(KeyCode.A))
        {
            LeftRightImg[0].color = ogColor;
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            LeftRightImg[1].color = new Color(0, 1, 0, 0.5f);
        }
        else if (Input.GetKey(KeyCode.D) && mainCamera.transform.position.x < 14f)
        {
            mainCamera.transform.Translate(cameraMoveAmount * Time.deltaTime, 0, 0);
        }
        else if (Input.GetKeyUp(KeyCode.D))
        {
            LeftRightImg[1].color = ogColor;
        }

        if (Input.GetKey(KeyCode.A) && mainCamera.transform.position.x <= 0f)
        {
            LeftRightImg[0].color = new Color(1, 0, 0, 0.5f);
        }
        else if (Input.GetKey(KeyCode.D) && mainCamera.transform.position.x >= 14f)
        {
            LeftRightImg[1].color = new Color(1, 0, 0, 0.5f);
        }
    }
}
