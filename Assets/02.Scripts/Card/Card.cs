using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum CardName
{
    Desert, Volcano, Walkway, Wormhole, Tax, Drum
}

public enum CardType
{
    None, Environment, Road, Castle
}

public enum CardTeam
{
    None, Team, Enemy
}

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    [SerializeField] private CardName cardName;
    [SerializeField] private CardType cardType;
    private CardTeam cardTeam;

    private CardManager cardManager;
    [SerializeField] private Slider sliderPrefab;

    BoxCollider2D boxColl;
    Transform ogParent;
    Slider pressSlider;
    RectTransform rect;
    Canvas canvas;
    Vector2 ogPos;

    private bool isDrag;
    private bool isUsed;

    private bool isPressed;
    private bool isWatching;

    void Start()
    {
        cardManager = FindAnyObjectByType<CardManager>();

        if (cardManager.GetManageType() == ManageType.Team)
        {
            cardTeam = CardTeam.Team;
        }
        else if (cardManager.GetManageType() == ManageType.Enemy)
        {
            cardTeam = CardTeam.Enemy;
        }

        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        boxColl = GetComponent<BoxCollider2D>();

        ogPos = rect.anchoredPosition;
        ogParent = transform.parent;
    }

    public CardName GetCardName()
    {
        return cardName;
    }

    public CardType GetCardType()
    {
        return cardType;
    }

    public void SetIsUsed(bool tf)
    {
        isUsed = tf;
    }

    public void SetCardTeam(CardTeam team)
    {
        cardTeam = team;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (cardTeam != CardTeam.Team)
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
        StopCoroutine(PressDurationCheck());
        if (pressSlider != null)
            Destroy(pressSlider.gameObject);

        rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
        cardManager.SetActiveCardDrop(true);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDrag)
            return;

        isDrag = false;

        if (isUsed == false)
        {
            ResetPos();
            cardManager.SetActiveCardDrop(false);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (cardTeam != CardTeam.Team)
            return;

        if (!isWatching)
        {
            isPressed = true;
            pressSlider = Instantiate(sliderPrefab, transform.parent);

            StartCoroutine(PressDurationCheck());
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (cardTeam != CardTeam.Team)
            return;

        isWatching = false;
    }

    private IEnumerator PressDurationCheck()
    {
        if (isPressed)
        {
            for (int i = 0; i < 10; i++)
            {
                yield return new WaitForSeconds(0.2f);
                pressSlider.value += 0.2f;

                if (i >= 9)
                {
                    boxColl.enabled = false;
                    StartCoroutine(ScaleAtMiddle());
                    isWatching = true;

                }
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;

        if (pressSlider != null)
            Destroy(pressSlider.gameObject);

        StopCoroutine(PressDurationCheck());
    }

    public IEnumerator ScaleAtMiddle()
    {
        transform.SetParent(ogParent.parent);

        if (pressSlider != null)
            Destroy(pressSlider.gameObject);

        rect.anchoredPosition = new Vector2(0, 0);
        rect.localScale = new Vector2(2f, 2f);

        for (int j = 0; j < 10; j++)
        {
            yield return new WaitForSeconds(0.5f);

            if (j >= 9)
            {
                ResetPos();
                StopCoroutine(PressDurationCheck());
            }

            if (isWatching)
                continue;
            else
                ResetPos();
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
}
