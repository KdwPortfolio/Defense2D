using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardManager : MonoBehaviour
{
    public static CardManager instance;
    TeamGenerator teamGenerator;
    [SerializeField] CardAffect cardAffect;

    [SerializeField] GameObject teamCardDrop;
    [SerializeField] GameObject[] environmentCardPrefab;
    [SerializeField] GameObject[] roadCardPrefab;
    [SerializeField] GameObject[] castleCardPrefab;
    [SerializeField] GameObject[] typeIconPrefab;

    int[] environmentCount;
    int[] roadCount;
    int[] castleCount;
    int index;
    int wasteCount = 0;
    int requireCount = 3;
    int currentCardCount = 0;
    int maxCardCount = 3;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        SetActiveCardDrop(false);

        teamGenerator = TeamGenerator.instance;

        environmentCount = new int[3];
        roadCount = new int[maxCardCount];
        castleCount = new int[maxCardCount];
    }

    public void WasteTeamUnit(Unit unit, UnitDrop whichDrop)
    {
        if (unit == null)
            return;

        index = whichDrop.GetUnitDropIndex();

        if (whichDrop.transform.childCount == 1 && whichDrop.transform.GetChild(0).TryGetComponent<Card>(out Card card))
        {
            GameManager.instance.WarnTxtAdd("이 자리에 이미 카드가 있습니다.");
            return;
        }      

        TeamGenerator.instance.SetMaxSpawn(-1);
        TeamGenerator.instance.SetCurrentSpawn(-1); 

        if (unit.GetCardType() == CardType.Environment)
        {
            GameObject icon = Instantiate(typeIconPrefab[0], new Vector3(whichDrop.transform.position.x -0.5f + (wasteCount * 0.5f), whichDrop.transform.position.y + 2f, whichDrop.transform.position.z), Quaternion.identity, whichDrop.transform);
            environmentCount[index]++;
        }
        else if (unit.GetCardType() == CardType.Road)
        {
            GameObject icon = Instantiate(typeIconPrefab[1], new Vector3(whichDrop.transform.position.x - 0.5f + (wasteCount * 0.5f), whichDrop.transform.position.y + 2f, whichDrop.transform.position.z), Quaternion.identity, whichDrop.transform);
            roadCount[index]++;
        }
        else if (unit.GetCardType() == CardType.Castle)
        {
            GameObject icon = Instantiate(typeIconPrefab[2], new Vector3(whichDrop.transform.position.x - 0.5f + (wasteCount * 0.5f), whichDrop.transform.position.y + 2f, whichDrop.transform.position.z), Quaternion.identity, whichDrop.transform);
            castleCount[index]++;
        }

        wasteCount = environmentCount[index] + roadCount[index] + castleCount[index];

        Destroy(unit.gameObject);

        if (wasteCount >= requireCount)
        {
            foreach (Transform childs in whichDrop.transform)
            {
                Destroy(childs.gameObject);
            }

            MakeTeamCard(environmentCount[index], roadCount[index], castleCount[index], whichDrop);  

            environmentCount[index] = 0;
            roadCount[index] = 0;
            castleCount[index] = 0;
            wasteCount = 0; 
        }
    }

    public void MakeTeamCard(int environment, int road, int castle, UnitDrop unitDrop)
    {
        if (currentCardCount >= maxCardCount)
            return;

        if (unitDrop == null)
            return;

        GameObject[] cardList = new GameObject[requireCount];
        int index = 0;

        for (; index < environment; index++)
        {
            cardList[index] = environmentCardPrefab[Random.Range(0, environmentCardPrefab.Length)];
        }

        for (; index < environment + road; index++)
        {
            cardList[index] = roadCardPrefab[Random.Range(0, roadCardPrefab.Length)];
        }

        for (; index < environment + road + castle; index++)
        {
            cardList[index] = castleCardPrefab[Random.Range(0, castleCardPrefab.Length)];
        }

        if (index == 0)
            return;

        GameObject cardPrefab = cardList[Random.Range(0, index)];
        GameObject card = Instantiate(cardPrefab, unitDrop.transform);

        currentCardCount++;
    }

    public void TeamCardCloseUp(GameObject card)
    {
        RectTransform cardRect = card.GetComponent<RectTransform>();

        cardRect.position = new Vector2(0f, 5f);
        cardRect.localScale = new Vector2(2f, 2f);
    }

    public void UseTeamCard(GameObject card)
    {
        CardName cardName = card.GetComponent<Card>().GetCardName();

        switch (cardName)
        {
            case CardName.Desert:
                cardAffect.Desert();
                break;

            case CardName.Volcano:
                cardAffect.Volcano();
                break;

            case CardName.Walkway:
                cardAffect.Walkway();
                break;

            case CardName.Wormhole:
                cardAffect.Wormhole();
                break;

            case CardName.Tax:
                cardAffect.Tax();
                break;

            case CardName.Drum:
                cardAffect.Drum();
                break;
        }

        currentCardCount--;
        teamGenerator.SetMaxSpawn(requireCount);

        Destroy(card);             
    }

    public void SetActiveCardDrop(bool tf)
    {
        teamCardDrop.SetActive(tf);
    }

    public void ColorUnitDrop(UnitDrop unitDrop, Color color)
    {
        Image unitDropImg = unitDrop.GetComponent<Image>();
        unitDropImg.color = color;
    }
}
