using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum HoleType
{
    None, First, Second
}

public class Wormhole : MonoBehaviour
{
    [SerializeField] private HoleType holeType;

    bool isOnArea;
    bool isFirstPlaced;

    Vector2 firstPos;
    Vector2 secondPos;

    void OnMouseDrag()
    {
        if (holeType == HoleType.First)
        {
            CardManager.instance.SetActiveRoadArea(true);

            gameObject.transform.position = Input.mousePosition;
        }
    }

    void OnMouseUp()
    {
        if (!isOnArea)
        {
            GameManager.instance.WarnTxtAdd("길 위에만 설치 가능합니다.");
            return;
        }

        if (holeType == HoleType.First)
        {
            firstPos = gameObject.transform.position;
        }
        else if (holeType == HoleType.Second)
        {
            if (Vector2.Distance(firstPos,secondPos) > 5f)
            {
                secondPos = gameObject.transform.position;
            }
            else
            {
                GameManager.instance.WarnTxtAdd("웜홀끼리 너무 가깝습니다.");
                return;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (!coll.gameObject.CompareTag("RoadArea"))
            return;

        isOnArea = true;
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (!coll.gameObject.CompareTag("RoadArea"))
            return;

        isOnArea = false;
    }
}
