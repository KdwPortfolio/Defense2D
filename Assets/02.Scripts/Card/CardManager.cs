using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CardManager : MonoBehaviour
{
    public static CardManager instance;
    public UnitGenerator unitGenerator;

    private RectTransform cardRect;

    private Vector2 ogPos;
    private Vector3 ogScale;

    [SerializeField] private GameObject cardDrop;
    [SerializeField] private GameObject[] unitDrops;

    [SerializeField] private SpriteRenderer Background;
    [SerializeField] private SpriteRenderer Road;
    [SerializeField] private Sprite[] backgrounds;
    [SerializeField] private Sprite[] roads;

    [SerializeField] private GameObject[] BgEffects;
    [SerializeField] private GameObject[] Castles;

    [SerializeField] private GameObject[] EnviornmentCards;
    [SerializeField] private GameObject[] RoadCards;
    [SerializeField] private GameObject[] CastleCards;

    private int environmentCount = 0;
    private int roadCount = 0;
    private int castleCount = 0;

    private int required = 3;
    private int currentCardCount = 0;
    private int maxCardCount = 3;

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
        SetActiveCardDrop(false);

        unitDrops = new GameObject[maxCardCount]; 
    }

    public void WasteUnit(Unit unit, UnitCardDrop whichDrop)
    {
        if (unit == null)
            return;

        CardType unitCardType = unit.cardType;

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
            MakeCard(environmentCount, roadCount, castleCount, whichDrop);

            environmentCount = 0;
            roadCount = 0;
            castleCount = 0;
        }
    }

    private void MakeCard(int environment, int road, int castle, UnitCardDrop unitDrop)
    {
        if (currentCardCount >= maxCardCount)
            return;

        if (unitDrop == null)
            return;

        GameObject[] cardList = new GameObject[required];
        int index = 0;

        for (; index < environment; index++)
        {
            cardList[index] = EnviornmentCards[Random.Range(0, EnviornmentCards.Length)];
        }

        for (; index < environment + road; index++)
        {
            cardList[index] = RoadCards[Random.Range(0, RoadCards.Length)];
        }

        for (; index < environment + road + castle; index++)
        {
            cardList[index] = CastleCards[Random.Range(0, CastleCards.Length)];
        }

        if (index <= 0)
            return;

        RectTransform dropRect = unitDrop.GetComponent<RectTransform>();

        GameObject cardPrefab = cardList[Random.Range(0, index)];
        GameObject card = Instantiate(cardPrefab, dropRect);

        currentCardCount++;
    }

    public void CardCloseUp(GameObject card)
    {
        cardRect = card.GetComponent<RectTransform>();

        ogPos = cardRect.anchoredPosition;
        ogScale = cardRect.localScale;

        cardRect.anchoredPosition = new Vector2(0f, 5f);
        cardRect.localScale = new Vector2(2f, 2f);
    }

    public void UseCard(GameObject card)
    {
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

        currentCardCount--;
        unitGenerator.SetMaxSpawn(+1);
        Destroy(card);             
    }

    public void SetActiveCardDrop(bool tf)
    {
        cardDrop.SetActive(tf);
    }

    public void ColorUnitDrop(UnitCardDrop unitDrop, Color color)
    {
        Image unitDropImg = unitDrop.GetComponent<Image>();
        unitDropImg.color = color;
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
            SetActiveBg(0, 2f);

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
        SetEnvironment(2, 8f);

        for (float time = 0f; time < 8f; time += 2f)
        {
            BgEffects[1].SetActive(true);
            DamageAll(5);
            SetColorAll(Color.red);

            yield return new WaitForSeconds(0.5f);

            BgEffects[1].SetActive(false);
            SetColorAll(Color.white);

            yield return new WaitForSeconds(1.5f);
        }
    }

    private void DamageAll(int value)
    {
        foreach (Unit unit in UnitManager.instance.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.SetHealth(value);
        }

        foreach (GameObject castleObj in Castles)
        {
            if (castleObj == null)
                continue;

            Castle castle = castleObj.GetComponent<Castle>();
            castle.GetHit(value);
        }
    }

    private void SetColorAll(Color color)
    {
        foreach (Unit unit in UnitManager.instance.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.SetColor(color);
        }

        foreach (GameObject castleObj in Castles)
        {
            if (castleObj == null)
                continue;

            Castle castle = castleObj.GetComponent<Castle>();
            castle.SetColor(color);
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
}
