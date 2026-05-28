
using UnityEngine;

public enum HoleType
{
    None, First, Second
}

public class Wormhole : MonoBehaviour
{
    [SerializeField] private HoleType holeType;

    [SerializeField] private GameObject[] roadAreas;
    [SerializeField] private GameObject secondHole;

    private Vector3 mousePos;

    private GameObject nextHole;

    private GameObject roadArea;
    private GameObject noRoadArea;

    bool isOnArea;
    bool isCanPlace;
    bool isPlaced;

    void Start()
    {
        roadArea = Instantiate(roadAreas[0], transform.parent);     
    }

    void Update()
    {
        if (isPlaced)
            return;

        gameObject.transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (holeType == HoleType.First)
        {
            if (!Input.GetMouseButtonDown(0))
                return; 

            if (!isOnArea)
            {
                GameManager.instance.WarnTxtAdd("길 위에만 설치 가능합니다.");
                return;
            }

            isPlaced = true;
            float firstXPos = gameObject.transform.position.x;

            nextHole = Instantiate(secondHole, transform.parent);
            noRoadArea = Instantiate(roadAreas[1], new Vector3(firstXPos, transform.position.y, transform.position.z), Quaternion.identity, transform.parent);
        }
        else if (holeType == HoleType.Second)
        {
            if (!Input.GetMouseButtonDown(0))
                return;

            if (!isOnArea)
            {
                GameManager.instance.WarnTxtAdd("길 위에만 설치 가능합니다.");
                return;
            }

            if (!isCanPlace)
            {
                GameManager.instance.WarnTxtAdd("웜홀끼리 너무 가깝습니다.");
                return;
            }

            isPlaced = true;
            roadArea.SetActive(false);
            noRoadArea.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (holeType == HoleType.First)
        {
            if (coll.gameObject == roadArea)
            {
                isOnArea = true;
            }
        }
        else if (holeType == HoleType.Second)
        {
            if (coll.gameObject == noRoadArea)
            {
                isCanPlace = false;
            }

            if (coll.gameObject == roadArea)
            {
                isOnArea = true;
            }
        }

        Debug.Log("길 위: " + isOnArea + " / " + "설치 가능: " + isCanPlace);
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (holeType == HoleType.First)
        {
            if (coll.gameObject == roadArea)
            {
                isOnArea = false;
            }
        }
        else if (holeType == HoleType.Second)
        {
            if (coll.gameObject == noRoadArea)
            {
                isCanPlace = true;
            }

            if (coll.gameObject == roadArea)
            {
                isOnArea = false;
            }

            Debug.Log("길 위: " + isOnArea + " / " + "설치 가능: " + isCanPlace);
        }
    }
}
