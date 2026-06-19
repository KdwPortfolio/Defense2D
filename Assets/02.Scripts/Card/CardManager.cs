using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardManager : MonoBehaviour
{
    [SerializeField] TeamType teamType;

    TeamGenerator teamGenerator;
    [SerializeField] CardAffect cardAffect;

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

    [SerializeField] Sprite cardBack;

    void Start()
    {
        teamGenerator = TeamGenerator.instance;

        environmentCount = new int[3];
        roadCount = new int[maxCardCount];
        castleCount = new int[maxCardCount];
    }

    public void WasteUnit(Unit unit, UnitDrop unitDrop)
    {
        if (unit == null)
            return;

        if (teamType == TeamType.Team)
        {
            index = unitDrop.GetUnitDropIndex();

            if (unitDrop.transform.childCount == 1 && unitDrop.transform.GetChild(0).TryGetComponent<Card>(out Card card))
            {
                GameManager.instance.WarnTxtAdd("이 자리에 이미 카드가 있습니다.");
                return;
            }

            TeamGenerator.instance.SetMaxSpawn(-1);
            TeamGenerator.instance.SetCurrentSpawn(-1);
        }     
        else if (teamType == TeamType.Enemy)
        {
            Debug.Log("적 유닛 사용");
        }

        CardType cardType = unit.GetCardType();
        int i = 0;

        switch (cardType)
        {
            case CardType.Environment:
                i = 0;
                environmentCount[index]++;
                break;
            case CardType.Road:
                i = 1;
                roadCount[index]++;
                break;
            case CardType.Castle:
                i = 2;
                castleCount[index]++;
                break;               
        }

        GameObject icon = Instantiate(typeIconPrefab[i],
                    new Vector3(unitDrop.transform.position.x - 0.5f + (wasteCount * 0.5f), unitDrop.transform.position.y + 2f, unitDrop.transform.position.z),
                    Quaternion.identity, unitDrop.transform);

        wasteCount = environmentCount[index] + roadCount[index] + castleCount[index];

        Destroy(unit.gameObject);

        if (wasteCount >= requireCount)
        {
            foreach (Transform childs in unitDrop.transform)
            {
                Destroy(childs.gameObject);
            }

            MakeCard(environmentCount[index], roadCount[index], castleCount[index], unitDrop);  

            environmentCount[index] = 0;
            roadCount[index] = 0;
            castleCount[index] = 0;
            wasteCount = 0; 
        }
    }

    public void MakeCard(int environment, int road, int castle, UnitDrop unitDrop)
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
        card.GetComponent<Card>().SetTeamType(teamType);

        if (teamType == TeamType.Enemy)
        {
            card.GetComponent<Image>().sprite = cardBack;
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(120f, 160f);

            for (int i = 0; i < card.transform.childCount; i++)
            {
                card.transform.GetChild(i).gameObject.SetActive(false);
            }
        }

        currentCardCount++;
    }

    public void TeamCardCloseUp(GameObject card)
    {
        RectTransform cardRect = card.GetComponent<RectTransform>();

        cardRect.position = new Vector2(0f, 5f);
        cardRect.localScale = new Vector2(2f, 2f);
    }

    public void UseCard(GameObject card)
    {
        CardName cardName = card.GetComponent<Card>().GetCardName();
        TeamType cardTeam = card.GetComponent<Card>().GetTeamType();

        switch (cardName)
        {
            case CardName.Desert:
                cardAffect.Desert();
                break;

            case CardName.Volcano:
                cardAffect.Volcano();
                break;

            case CardName.Walkway:
                cardAffect.Walkway(cardTeam);
                break;

            case CardName.Wormhole:
                cardAffect.Wormhole(cardTeam);
                break;

            case CardName.Tax:
                cardAffect.Tax(cardTeam);
                break;

            case CardName.Drum:
                cardAffect.Drum(cardTeam);
                break;
        }

        currentCardCount--;
        teamGenerator.SetMaxSpawn(requireCount);

        Destroy(card);             
    }

    public void ColorUnitDrop(UnitDrop unitDrop, Color color)
    {
        Image unitDropImg = unitDrop.GetComponent<Image>();
        unitDropImg.color = color;
    }
}
