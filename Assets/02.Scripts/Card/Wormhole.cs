
using UnityEngine;

public enum HoleType
{
    None, First, Second
}

public class Wormhole : MonoBehaviour
{
    [SerializeField] private HoleType holeType;

    private CardAffect cardAffect;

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

    void Awake()
    {
        roadArea = gameObject.transform.parent.gameObject;

        roadArea.GetComponent<BoxCollider2D>().enabled = false;
        roadArea.GetComponent<SpriteRenderer>().enabled = false;
    }

    void Start()
    {
        cardAffect = FindAnyObjectByType<CardAffect>();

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
            noRoadArea = Instantiate(noRoadPrefab, new Vector3(transform.position.x, roadArea.transform.position.y, transform.position.z), Quaternion.identity, transform.parent);

            GameObject obj = Instantiate(secondHolePrefab, transform.parent);
            secondHole = obj.GetComponent<Wormhole>();

            if (secondHole != null)
            {
                secondHole.SetHoleType(HoleType.Second);

                SetPair(this, secondHole);
                secondHole.SetPair(this, secondHole);
                secondHole.SetNoRoadArea(noRoadArea);
            }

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

            CompareXPos();

            noRoadArea = firstHole.GetNoRoadArea();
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
            if (coll.CompareTag("RoadArea"))
            {
                isOnArea = true;
            }

            if (coll.TryGetComponent<Unit>(out Unit unit) && isPlaced)
            {
                if (secondHole == null)
                    return;

                if (unit.GetTeamType() == TeamType.Team)
                    unit.gameObject.transform.position = new Vector3(secondHole.transform.position.x + 0.5f, -1.5f, transform.position.z);
            }
        }
        else if (holeType == HoleType.Second)
        {
            if (coll.CompareTag("NoRoadArea"))
            {
                isCanPlace = false;
            }
            else if (coll.CompareTag("RoadArea"))
            {
                isOnArea = true;
            }

            if (coll.TryGetComponent<Unit>(out Unit unit) && isPlaced)
            {
                if (firstHole == null)
                    return;

                if (unit.GetTeamType() == TeamType.Enemy)
                    unit.gameObject.transform.position = new Vector3(firstHole.transform.position.x - 0.5f, unit.gameObject.transform.position.y, transform.position.z);
            }
        }

        if (coll.TryGetComponent<Hit>(out Hit hit))
        {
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

    public GameObject GetNoRoadArea()
    {
        return noRoadArea;
    }

    public HoleType GetHoleType()
    {
        return holeType;
    }

    public void SetHoleType(HoleType type)
    {
        holeType = type;
    }

    public void SetNoRoadArea(GameObject obj)
    {
        noRoadArea = obj;
    }

    public void SetPair(Wormhole first, Wormhole second)
    {
        firstHole = first;
        secondHole = second;
    }

    private void CompareXPos()
    {
        if (firstHole == null || secondHole == null)
            return;

        Wormhole left;
        Wormhole right;

        if (firstHole.transform.position.x <= secondHole.transform.position.x)
        {
            left = firstHole;
            right = secondHole;
        }
        else
        {
            left = secondHole;
            right = firstHole;
        }

        left.SetHoleType(HoleType.First);
        right.SetHoleType(HoleType.Second);

        left.SetPair(left, right);
        right.SetPair(left, right);
    }
    
    private void DecreaseHitCount()
    {
        if (firstHole == null || secondHole == null)
            return;

        if (this != firstHole)
        {
            firstHole.DecreaseHitCount();
            return;
        }

        hitCount--;
        Debug.Log(hitCount + " / 5");

        if (hitCount <= 0)
        {
            cardAffect.SetIsCardActive(cardAffect.GetIsRoadCardActive(), false);

            if (holeType == HoleType.First)
            {
                if (secondHole != null)
                    Destroy(secondHole.gameObject);
            }
            else if (holeType == HoleType.Second)
            {
                if (firstHole != null)
                    Destroy(firstHole.gameObject);
            }

            Destroy(gameObject);
        }
    }
}
