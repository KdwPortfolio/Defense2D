
using UnityEngine;

public enum HoleType
{
    None, First, Second
}

public class Wormhole : MonoBehaviour
{
    [SerializeField] private HoleType holeType;

    private GameObject roadArea;
    private GameObject noRoadArea;
    [SerializeField] private GameObject noRoadPrefab;

    private GameObject firstHole;
    private GameObject secondHole;
    [SerializeField] private GameObject secondHolePrefab;


    bool isOnArea;
    bool isCanPlace;
    bool isPlaced;

    bool isDonePlace;

    void Start()
    {
        roadArea = gameObject.transform.parent.gameObject;

        roadArea.GetComponent<BoxCollider2D>().enabled = true;
        roadArea.GetComponent<SpriteRenderer>().enabled = true;
    }

    void Update()
    {
        if (isPlaced)
            return;

        Vector3 camPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        camPos.y = roadArea.transform.position.y;
        camPos.z = 0;
        gameObject.transform.position = camPos;

        if (holeType == HoleType.First)
        {
            if (!Input.GetMouseButtonDown(0))
                return; 

            if (!isOnArea)
            {
                GameManager.instance.WarnTxtAdd("길 위에만 설치 가능합니다.");
                return;
            }

            firstHole = gameObject;
            isPlaced = true;

            secondHole = Instantiate(secondHolePrefab, transform.parent);
            noRoadArea = Instantiate(noRoadPrefab, new Vector3(firstHole.transform.position.x, roadArea.transform.position.y, transform.position.z), Quaternion.identity, transform.parent);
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

            Destroy(noRoadArea);

            roadArea.GetComponent<BoxCollider2D>().enabled = false;
            roadArea.GetComponent<SpriteRenderer>().enabled = false;

            isDonePlace = true;
            isPlaced = true;
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (holeType == HoleType.First)
        {
            if (coll.gameObject.CompareTag("RoadArea"))
            {
                isOnArea = true;
            }

            if (isDonePlace && coll.gameObject.TryGetComponent<Unit>(out Unit unit))
            {
                Debug.Log("SecondHole과 충돌!" + secondHole.transform.position + "으로 이동");
                unit.gameObject.transform.position = secondHole.transform.position;
            }
        }
        else if (holeType == HoleType.Second)
        {
            if (coll.gameObject.CompareTag("NoRoadArea"))
            {
                isCanPlace = false;
            }

            if (coll.gameObject.CompareTag("RoadArea"))
            {
                isOnArea = true;
            }

            if (isDonePlace && coll.gameObject.TryGetComponent<Unit>(out Unit unit))
            {
                Debug.Log("FirstHole과 충돌!" + firstHole.transform.position + "으로 이동");
                unit.gameObject.transform.position = firstHole.transform.position;
            }
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (holeType == HoleType.First)
        {
            if (coll.gameObject.CompareTag("RoadArea"))
            {
                isOnArea = false;
            }
        }
        else if (holeType == HoleType.Second)
        {
            if (coll.gameObject.CompareTag("NoRoadArea"))
            {
                isCanPlace = true;
            }

            if (coll.gameObject.CompareTag("RoadArea"))
            {
                isOnArea = false;
            }
        }        
    }
}
