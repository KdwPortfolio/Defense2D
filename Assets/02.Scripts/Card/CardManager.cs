using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardManager : MonoBehaviour
{
    public static CardManager instance;
    public UnitGenerator unitGenerator;

    private Animator anim;

    [SerializeField] private GameObject cardDrop;

    [SerializeField] private SpriteRenderer background;
    [SerializeField] private SpriteRenderer road;
    [SerializeField] private Sprite[] backgrounds;
    [SerializeField] private Sprite[] roads;
    
    [SerializeField] private Transform enviornmentPanel;
    [SerializeField] private Transform roadPanel;
    [SerializeField] private Transform castlePanel;

    [SerializeField] private GameObject[] bgEffects;
    [SerializeField] private GameObject[] castles;

    [SerializeField] private GameObject[] typeIcons;

    [SerializeField] private GameObject[] enviornmentCards;
    [SerializeField] private GameObject[] roadCards;
    [SerializeField] private GameObject[] castleCards;

    [SerializeField] private GameObject walkway;
    [SerializeField] private GameObject firstWormhole;
    [SerializeField] private GameObject goldDropEffect;
    [SerializeField] private Image goldIcon;
    [SerializeField] private Sprite[] goldIconPrefabs;

    [SerializeField] private GameObject drumMan;
    [SerializeField] private GameObject wavePrefab;


    private int[] environmentCount;
    private int[] roadCount;
    private int[] castleCount;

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

        environmentCount = new int[3];
        roadCount = new int[maxCardCount];
        castleCount = new int[maxCardCount];
        goldIcon.sprite = goldIconPrefabs[0];

        bgEffects[0].SetActive(false);
        bgEffects[1].SetActive(false);
    }

    public void WasteUnit(Unit unit, UnitCardDrop whichDrop)
    {
        if (unit == null)
            return;

        if (whichDrop.transform.childCount == 1 && whichDrop.transform.GetChild(0).TryGetComponent<Card>(out Card card))
        {
            GameManager.instance.WarnTxtAdd("이 자리에 이미 카드가 있습니다.");
            return;
        }

        CardType unitCardType = unit.cardType;
        int index = whichDrop.GetUnitDropIndex();
        int wastedCount = environmentCount[index] + roadCount[index] + castleCount[index];

        Destroy(unit.gameObject);
        unitGenerator.SetMaxSpawn(-1);
        unitGenerator.SetCurrentSpawn(-1);

        if (unit.cardType == CardType.Environment)
        {
            GameObject icon = Instantiate(typeIcons[0], new Vector3(whichDrop.transform.position.x -0.5f + (wastedCount * 0.5f), whichDrop.transform.position.y + 2f, whichDrop.transform.position.z), Quaternion.identity, whichDrop.transform);
            environmentCount[index]++;
        }
        else if (unit.cardType == CardType.Road)
        {
            GameObject icon = Instantiate(typeIcons[1], new Vector3(whichDrop.transform.position.x - 0.5f + (wastedCount * 0.5f), whichDrop.transform.position.y + 2f, whichDrop.transform.position.z), Quaternion.identity, whichDrop.transform);
            roadCount[index]++;
        }
        else if (unit.cardType == CardType.Castle)
        {
            GameObject icon = Instantiate(typeIcons[2], new Vector3(whichDrop.transform.position.x - 0.5f + (wastedCount * 0.5f), whichDrop.transform.position.y + 2f, whichDrop.transform.position.z), Quaternion.identity, whichDrop.transform);
            castleCount[index]++;
        }

        if (whichDrop.transform.childCount >= required)
        {
            foreach (Transform childs in whichDrop.transform)
            {
                Destroy(childs.gameObject);
            }

            MakeCard(environmentCount[index], roadCount[index], castleCount[index], whichDrop);  

            environmentCount[index] = 0;
            roadCount[index] = 0;
            castleCount[index] = 0;
            wastedCount = 0; 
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
            cardList[index] = enviornmentCards[Random.Range(0, enviornmentCards.Length)];
        }

        for (; index < environment + road; index++)
        {
            cardList[index] = roadCards[Random.Range(0, roadCards.Length)];
        }

        for (; index < environment + road + castle; index++)
        {
            cardList[index] = castleCards[Random.Range(0, castleCards.Length)];
        }

        if (index <= 0)
            return;

        GameObject cardPrefab = cardList[Random.Range(0, index)];
        GameObject card = Instantiate(cardPrefab, unitDrop.transform);

        currentCardCount++;
    }

    public void CardCloseUp(GameObject card)
    {
        RectTransform cardRect = card.GetComponent<RectTransform>();

        cardRect.position = new Vector2(0f, 5f);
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
                Desert();
            }
            else if (cardName == CardName.Volcano)
            {
                Volcano();
            }
        }
        else if (cardType == CardType.Road)
        {
            if (cardName == CardName.Walkway)
            {
                Walkway();
            }
            else if (cardName == CardName.Wormhole)
            {
                Wormhole();
            }
        }
        else if (cardType == CardType.Castle)
        {
            if (cardName == CardName.Tax)
            {
                Tax();
            }
            else if (cardName == CardName.Drum)
            {
                Drum();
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
        background.sprite = backgrounds[index];
        road.sprite = roads[index];

        yield return new WaitForSeconds(time);

        background.sprite = backgrounds[0];
        road.sprite = roads[0];
    }

    public void SetActiveBg(int index, float time)
    {
        StartCoroutine(SetActiveBgAffect(index, time));
    }

    private IEnumerator SetActiveBgAffect(int index, float time)
    {
        bgEffects[index].SetActive(true);

        yield return new WaitForSeconds(time);

        bgEffects[index].SetActive(false);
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
            bgEffects[1].SetActive(true);
            DamageAll(10);
            SetColorAll(Color.red);

            yield return new WaitForSeconds(0.5f);

            bgEffects[1].SetActive(false);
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

        foreach (GameObject castleObj in castles)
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

        foreach (GameObject castleObj in castles)
        {
            if (castleObj == null)
                continue;

            Castle castle = castleObj.GetComponent<Castle>();
            castle.SetColor(color);
        }
    }

    public void Walkway()
    {
        StartCoroutine(WalkwayStay());
    }

    private IEnumerator WalkwayStay()
    {
        GameObject walkwayObj = Instantiate(walkway, roadPanel);
        yield return new WaitForSeconds(10f);

        Destroy(walkwayObj);
    }

    public void Wormhole()
    {
        GameObject firstHole = Instantiate(firstWormhole, roadPanel);
    }

    public void Tax()
    {
        GameObject obj = Instantiate(goldDropEffect, castles[0].transform);
        StartCoroutine(TaxAffect());
    }

    private IEnumerator TaxAffect()
    {
        float goldIncreaseRate = GameManager.instance.GetGoldIncreaseRate();

        GameManager.instance.SetGold(25);
        GameManager.instance.SetGoldIncreaseRate(goldIncreaseRate);
        GameManager.instance.SetActiveDebuffText(true);
        goldIcon.sprite = goldIconPrefabs[1];

        yield return new WaitForSeconds(15f);
        GameManager.instance.SetGoldIncreaseRate(-goldIncreaseRate);
        GameManager.instance.SetActiveDebuffText(false);
        goldIcon.sprite = goldIconPrefabs[0];
    }
    public void Drum()
    {
        StartCoroutine(DrumDelay());
    }

    private IEnumerator DrumDelay()
    {
        GameObject obj = Instantiate(drumMan, castles[0].transform);
        anim = obj.GetComponent<Animator>();

        for (float t = 0; t < 0.8f; t += 0.1f)
        {
            gameObject.transform.Translate(0.1f, 0.1f, 0);
            yield return new WaitForSeconds(0.1f);
        }

        GameObject obj2 = Instantiate(wavePrefab, castles[0].transform);
        anim.SetBool("isReadyDrum", true);
    }
}
