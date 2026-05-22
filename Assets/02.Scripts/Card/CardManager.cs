using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    public UnitGenerator unitGenerator;
    private CardType cardType;

    RectTransform cardPos;

    [SerializeField] private GameObject[] EnviornmentCards;
    [SerializeField] private GameObject[] RoadCards;
    [SerializeField] private GameObject[] CastleCards;


    private int environmentCount = 0;
    private int roadCount = 0;
    private int castleCount = 0;

    private int required = 3;
    private int cardCount = 0;

    void Start()
    {
        cardPos = GetComponent<RectTransform>();
    }

    private void WasteUnit(GameObject unit)
    {
        Destroy(unit);
        unitGenerator.SetMaxSpawn(-1);
        unitGenerator.SetCurrentSpawn(-1);

        if (unit.GetComponent<Unit>().cardType == CardType.Enviornment)
        {
            environmentCount++;
        }
        else if (unit.GetComponent<Unit>().cardType == CardType.Road)
        {
            roadCount++;
        }
        else if (unit.GetComponent<Unit>().cardType == CardType.Castle)
        {
            castleCount++;
        }

        Debug.Log("유닛 분해 완료");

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

        cardPos.anchoredPosition = new Vector2(310 + (150 * cardCount), -365);
        GameObject selectedCard = Instantiate(cardList[Random.Range(0, index)], cardPos.anchoredPosition, Quaternion.identity);
    }
}
