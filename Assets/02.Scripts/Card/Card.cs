using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum CardName
{
    Desert, Volcano, Walkway, Wormhole, Tax, Drum
}

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] CardType cardType;
    [SerializeField] CardName cardName;
    TeamType teamType;  

    CardManager teamCardManager;

    BoxCollider2D boxColl;
    Transform ogParent;
    Slider pressSlider;
    RectTransform rect;
    Canvas canvas;
    Vector2 ogPos;

    bool isDrag;
    bool isWatching;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        boxColl = GetComponent<BoxCollider2D>();
    }

    void Start()
    {
        GameObject obj = GameObject.FindGameObjectWithTag("TeamCardManager");
        teamCardManager = obj.GetComponent<CardManager>();

        ogPos = rect.anchoredPosition;
        ogParent = transform.parent;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (teamType != TeamType.Team)
            return;

        if (isWatching)
            return;

        isDrag = true;
        boxColl.enabled = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDrag)
            return;

        isWatching = false;

        rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDrag)
            return;

        isDrag = false;

        float distance = Vector2.Distance(rect.anchoredPosition, ogPos);
        Debug.Log(distance);

        if (distance >= 300f)
        {
            teamCardManager.UseCard(this.gameObject);
        }
        else
        {
            ResetPos();
        }
    }

    public void ScaleAtMiddle()
    {
        if (!isWatching)
        {
            transform.SetParent(ogParent.parent);

            if (pressSlider != null)
                Destroy(pressSlider.gameObject);

            rect.anchoredPosition = new Vector2(0, 0);
            rect.localScale = new Vector2(2f, 2f);

            isWatching = true;
        }
        else if (isWatching)
        {
            ResetPos();
            isWatching = false;
        }
    }

    public void ResetPos()
    {
        if (pressSlider != null)
            Destroy(pressSlider.gameObject);

        transform.SetParent(ogParent);

        rect.anchoredPosition = ogPos;
        rect.localScale = Vector2.one;
    }

    public CardName GetCardName()
    {
        return cardName;
    }

    public TeamType GetTeamType()
    {
        return teamType;
    }

    public CardType GetCardType()
    {
        return cardType;
    }
    public void SetTeamType(TeamType cardTeam)
    {
        teamType = cardTeam;
    }
}
