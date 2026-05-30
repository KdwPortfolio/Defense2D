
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

    private Wormhole firstHole;
    private Wormhole secondHole;
    [SerializeField] private GameObject secondHolePrefab;

    private int hitCount;

    bool isOnArea;
    bool isCanPlace;
    bool isPlaced;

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

            firstHole = this;
            GameObject obj = Instantiate(secondHolePrefab, transform.parent);
            secondHole = obj.GetComponent<Wormhole>();

            noRoadArea = Instantiate(noRoadPrefab, new Vector3(transform.position.x, roadArea.transform.position.y, transform.position.z), Quaternion.identity, transform.parent);

            isPlaced = true;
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

            if (secondHole == null)
            {
                SetHoleType(this, HoleType.Second);
            }

            Destroy(noRoadArea);

            roadArea.GetComponent<BoxCollider2D>().enabled = false;
            roadArea.GetComponent<SpriteRenderer>().enabled = false;
            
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

            if (coll.gameObject.TryGetComponent<Unit>(out Unit unit) && isPlaced)
            {
                if (secondHole == null)
                    return;

                if (unit.GetComponent<TeamCheck>().TeamType == TeamType.Team)
                    unit.gameObject.transform.position = secondHole.transform.position;
            }
        }
        else if (holeType == HoleType.Second)
        {
            if (coll.gameObject.CompareTag("NoRoadArea"))
            {
                isCanPlace = false;
            }
            else if (coll.gameObject.CompareTag("RoadArea"))
            {
                isOnArea = true;
            }

            if (coll.gameObject.TryGetComponent<Unit>(out Unit unit) && isPlaced)
            {
                if (secondHole == null)
                    return;

                if (unit.GetComponent<TeamCheck>().TeamType == TeamType.Enemy)
                    unit.gameObject.transform.position = firstHole.transform.position;
            }
        }

        if (coll.TryGetComponent<Hit>(out Hit hit))
        {
            if (secondHole == null)
                return;

            DecreaseHitCount();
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

    public HoleType GetHoleType()
    {
        return holeType;
    }

    public void SetHoleType(Wormhole hole, HoleType type)
    {
        hole.holeType = type;
    }

    private void DecreaseHitCount()
    {
        hitCount--;

        if (hitCount <= 0)
        {
            if (holeType == HoleType.First)
                Destroy(secondHole.gameObject);
            else if (holeType == HoleType.Second)
                Destroy(firstHole.gameObject);

            Destroy(this.gameObject);
        }
    }
}
