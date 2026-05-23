using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CardManager : MonoBehaviour
{
    public static CardManager instance;
    public UnitGenerator unitGenerator;

    [SerializeField] private RectTransform cardParent;
    [SerializeField] private GameObject confirm;

    private GameObject selectedCard;
    private RectTransform selectedCardRect;

    private Vector2 ogPos;
    private Vector3 ogScale;

    [SerializeField] private GameObject cardDrop;
    [SerializeField] private Image unitDrop;

    [SerializeField] private SpriteRenderer Background;
    [SerializeField] private SpriteRenderer Road;
    [SerializeField] private GameObject[] BgEffects;
    [SerializeField] private GameObject[] Castles;

    [SerializeField] private Sprite[] backgrounds;
    [SerializeField] private Sprite[] roads;

    [SerializeField] private GameObject[] EnviornmentCards;
    [SerializeField] private GameObject[] RoadCards;
    [SerializeField] private GameObject[] CastleCards;

    private int environmentCount = 0;
    private int roadCount = 0;
    private int castleCount = 0;

    private int required = 3;
    private int cardCount = 0;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        SetActiveConfirm(false);
        SetActiveCardDrop(false);
        ColorUnitDrop(Color.white);
    }

    public void WasteUnit(Unit unit)
    {
        Destroy(unit.gameObject);
        unitGenerator.SetMaxSpawn(-1);
        unitGenerator.SetCurrentSpawn(-1);

        if (unit.cardType == CardType.Environment)
        {
            environmentCount++;
        }
        else if (unit.cardType == CardType.Road)
        {
            roadCount++;
        }
        else if (unit.cardType == CardType.Castle)
        {
            castleCount++;
        }


        if (environmentCount + roadCount + castleCount >= required)
        {
            MakeCard(environmentCount, roadCount, castleCount);
            cardCount++;

            environmentCount = 0;
            roadCount = 0;
            castleCount = 0;
        }
    }

    private void MakeCard(int environement, int road, int castle)
    {
        GameObject[] cardList = new GameObject[required];
        int index = 0;

        for (; index < environement; index++)
        {
            cardList[index] = EnviornmentCards[Random.Range(0, EnviornmentCards.Length)];
        }

        for (; index < environement + road; index++)
        {
            cardList[index] = RoadCards[Random.Range(0, RoadCards.Length)];
        }
        
        for (; index < road + castle; index++)
        {
            cardList[index] = CastleCards[Random.Range(0, CastleCards.Length)];
        }

        GameObject cardPrefab = cardList[Random.Range(0, index)];
        GameObject newCard = Instantiate(cardPrefab, cardParent);

        RectTransform rect = newCard.GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(310 + (250 * cardCount), -365);
        rect.localScale = new Vector2(1, 1);
    }

    public void CardCloseUp(GameObject card)
    {
        selectedCard = card;
        selectedCardRect = selectedCard.GetComponent<RectTransform>();

        ogPos = selectedCardRect.anchoredPosition;
        ogScale = selectedCardRect.localScale;

        selectedCardRect.anchoredPosition = new Vector2(0f, 0f);
        selectedCardRect.localScale = new Vector3(2f, 2f, 1);
    }

    public void UseCard()
    {
        Card card = selectedCard.GetComponent<Card>();

        CardType cardType = card.GetComponent<Card>().GetCardType();
        CardName cardName = card.GetComponent<Card>().GetCardName();

        if (cardType == CardType.Environment)
        {
            if (cardName == CardName.Desert)
            {
                CardManager.instance.Desert();
            }
            else if (cardName == CardName.Volcano)
            {
                CardManager.instance.Volcano();
            }
        }
        else if (cardType == CardType.Road)
        {
            if (cardName == CardName.Walkway)
            {
                CardManager.instance.Walkway();
            }
            else if (cardName == CardName.Wormhole)
            {
                CardManager.instance.Wormhole();
            }
        }
        else if (cardType == CardType.Castle)
        {
            if (cardName == CardName.Tax)
            {
                CardManager.instance.Tax();
            }
            else if (cardName == CardName.Missile)
            {
                CardManager.instance.Missile();
            }
        }

        SetActiveConfirm(false);
        Destroy(selectedCard);
        selectedCard = null;
    }

    public void CancelUse()
    {
        SetActiveConfirm(false);

        selectedCardRect.anchoredPosition = ogPos;
        selectedCardRect.localScale = ogScale;

        selectedCard = null;
    }

    public void SetActiveCardDrop(bool tf)
    {
        cardDrop.SetActive(tf);
    }

    public void ColorUnitDrop(Color color)
    {
        unitDrop.color = color;
    }

    public void SetEnvironment(int index, float time)
    {
        StartCoroutine(SetEnvironmentAffect(index, time));
    }

    private IEnumerator SetEnvironmentAffect(int index, float time)
    {
        Background.sprite = backgrounds[index];
        Road.sprite = roads[index];

        yield return new WaitForSeconds(time);

        Background.sprite = backgrounds[0];
        Road.sprite = roads[0];
    }

    public void SetActiveBg(int index, float time)
    {
        StartCoroutine(SetActiveBgAffect(index, time));
    }

    private IEnumerator SetActiveBgAffect(int index, float time)
    {
        BgEffects[index].SetActive(true);

        yield return new WaitForSeconds(time);

        BgEffects[index].SetActive(false);
    }

    public void Desert()
    {
        StartCoroutine(DesertAffect());
    }

    private IEnumerator DesertAffect()
    {
        SetEnvironment(1, 10f);

        for (float time = 0f; time < 10f; time += 2f)
        {
            SetActiveBg(0, 1f);

            foreach (Unit unit in UnitManager.instance.GetUnitLists())
            {
                if (unit == null)
                    continue;

                unit.SetMoveSpeed(0.7f);
            }

            yield return new WaitForSeconds(2f);
        }

        foreach (Unit unit in UnitManager.instance.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.OgMoveSpeed();
        }
    }

    public void Volcano()
    {
        StartCoroutine(VolcanoAffect());
    }

    private IEnumerator VolcanoAffect()
    {
        SetEnvironment(1, 8f);

        foreach (Unit unit in UnitManager.instance.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.SetHealth(-5);
        }

        for (float time = 0f; time < 8f; time += 2f)
        {
            yield return new WaitForSeconds(2f);

            SetActiveBg(1, 1f);
        }
    }

    public void Walkway()
    {

    }

    public void Wormhole()
    {

    }

    public void Tax()
    {

    }

    public void Missile()
    {

    }

    IEnumerator Delay(float time)
    {
        yield return new WaitForSeconds(time);
    }

    public void SetActiveConfirm(bool tf)
    {
        if (confirm != null)
            confirm.SetActive(tf);
    }
}
