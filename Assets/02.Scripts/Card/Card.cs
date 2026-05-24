using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public enum CardName
{
    Desert, Volcano, Walkway, Wormhole, Tax, Missile
}

public enum CardType
{
    None, Environment, Road, Castle
}

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private CardName cardName;
    [SerializeField] private CardType cardType;

    RectTransform rect;
    Canvas canvas;

    Vector2 ogPos;
    bool isDrag;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public CardName GetCardName()
    {
        return cardName;
    }

    public CardType GetCardType()
    {
        return cardType;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        ogPos = rect.anchoredPosition;
        isDrag = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDrag)
            return;

        rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
        CardManager.instance.SetActiveCardDrop(true);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDrag)
            return;

        isDrag = false;
        ResetPos();
    }

    public void ResetPos()
    {
        rect.anchoredPosition = ogPos;
        rect.localScale = new Vector2(1f, 1f);
    }
}
