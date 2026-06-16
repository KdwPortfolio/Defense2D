using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardManager : MonoBehaviour
{
    [SerializeField] TeamType teamType;

    [SerializeField] CardAffect cardAffect;
    [SerializeField] UnitGenerator unitGenerator;

    [SerializeField] Transform cardDrop;

    [SerializeField] GameObject[] typeIconPrefab;
    [SerializeField] GameObject[] enviornmentCardPrefab;
    [SerializeField] GameObject[] roadCardPrefab;
    [SerializeField] GameObject[] castleCardPrefab;

    [SerializeField] private Sprite cardBack;

    private int[] environmentCount;
    private int[] roadCount;
    private int[] castleCount;

    private int index;
    private int wasteCount = 0;
    private int required = 3;
    private int currentCardCount = 0;
    private int maxCardCount = 3;

    void Start()
    {
        SetActiveCardDrop(false);

        environmentCount = new int[3];
        roadCount = new int[maxCardCount];
        castleCount = new int[maxCardCount];
    }

    public void WasteUnit(Unit unit, UnitCardDrop whichDrop)
    {
        index = whichDrop.GetUnitDropIndex();

        if (teamType == TeamType.Team)
        {
            if (unit == null)
                return;

            if (whichDrop.transform.childCount == 1 && whichDrop.transform.GetChild(0).TryGetComponent<Card>(out Card card))
            {
                GameManager.instance.WarnTxtAdd("이 자리에 이미 카드가 있습니다.");
                return;
            }

            wasteCount = environmentCount[index] + roadCount[index] + castleCount[index];
            unitGenerator.SetMaxSpawn(-1);
            unitGenerator.SetCurrentSpawn(-1);
        }
        else if (teamType == TeamType.Enemy)
        {
            if (unit == null)
                return;

            wasteCount++;
        }     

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

        Destroy(unit.gameObject);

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
            wasteCount = 0; 
        }
    }

    public void MakeCard(int environment, int road, int castle, UnitCardDrop unitDrop)
    {
        if (currentCardCount >= maxCardCount)
            return;

        if (unitDrop == null)
            return;

        GameObject[] cardList = new GameObject[required];
        int index = 0;

        for (; index < environment; index++)
        {
            cardList[index] = enviornmentCardPrefab[Random.Range(0, enviornmentCardPrefab.Length)];
        }

        for (; index < environment + road; index++)
        {
            cardList[index] = roadCardPrefab[Random.Range(0, roadCardPrefab.Length)];
        }

        for (; index < environment + road + castle; index++)
        {
            cardList[index] = castleCardPrefab[Random.Range(0, castleCardPrefab.Length)];
        }

        if (index <= 0)
            return;

        GameObject cardPrefab = cardList[Random.Range(0, index)];
        GameObject card = Instantiate(cardPrefab, unitDrop.transform);

        if (teamType == TeamType.Enemy)
        {
            Image img = card.GetComponent<Image>();
            img.sprite = cardBack;
        }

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
        CardName cardName = card.GetComponent<Card>().GetCardName();

        if (cardName == CardName.Desert)
        {
            cardAffect.Desert();
        }
        else if (cardName == CardName.Volcano)
        {
            cardAffect.Volcano();
        }
        else if(cardName == CardName.Walkway)
        {
            cardAffect.Walkway();
        }
        else if (cardName == CardName.Wormhole)
        {
            cardAffect.Wormhole();
        }
        else if(cardName == CardName.Tax)
        {
            cardAffect.Tax();
        }
        else if (cardName == CardName.Drum)
        {
            cardAffect.Drum();
        }

        currentCardCount--;
        unitGenerator.SetMaxSpawn(+1);
        Destroy(card);             
    }

    public void SetActiveCardDrop(bool tf)
    {
        cardDrop.gameObject.SetActive(tf);
    }

    public void ColorUnitDrop(UnitCardDrop unitDrop, Color color)
    {
        Image unitDropImg = unitDrop.GetComponent<Image>();
        unitDropImg.color = color;
    }
}
