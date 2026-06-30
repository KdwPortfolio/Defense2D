
using UnityEngine;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    [SerializeField] Image[] LeftRightImg;

    Color ogColor;

    float cameraMoveAmount = 3f;

    void Start()
    {
        ogColor = LeftRightImg[0].color;
    }

    void Update()
    {
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, 0f, 14f), 0, transform.position.z);

        if (Input.GetKey(KeyCode.A))
        {
            gameObject.transform.Translate(-cameraMoveAmount * Time.deltaTime, 0, 0);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            gameObject.transform.Translate(cameraMoveAmount * Time.deltaTime, 0, 0);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            LeftRightImg[0].color = new Color(0, 1, 0, 0.5f);

            if (transform.position.x <= 0f)
                LeftRightImg[0].color = new Color(1, 0, 0, 0.5f);
        }
        else if (Input.GetKeyUp(KeyCode.A))
        {
            LeftRightImg[0].color = ogColor;
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            LeftRightImg[1].color = new Color(0, 1, 0, 0.5f);

            if (transform.position.x >= 14f)
                LeftRightImg[1].color = new Color(1, 0, 0, 0.5f);
        }
        else if (Input.GetKeyUp(KeyCode.D))
        {
            LeftRightImg[1].color = ogColor;
        }
    }
}
