using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum ManageType
{
    None, Team, Enemy
}

public class CardManager : MonoBehaviour
{
    [SerializeField] private ManageType manageType;

    private UnitGenerator unitGenerator;
    private EnemyGenerator enemyGenerator;

    private Animator anim;

    [SerializeField] private GameObject cardDrop;

    [SerializeField] private GameObject[] typeIcons;

    [SerializeField] private GameObject[] enviornmentCards;
    [SerializeField] private GameObject[] roadCards;
    [SerializeField] private GameObject[] castleCards;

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

        if (manageType == ManageType.Team)
        {
            unitGenerator = FindAnyObjectByType<UnitGenerator>();
        }
        else if (manageType == ManageType.Enemy)
        {
            enemyGenerator = FindAnyObjectByType<EnemyGenerator>();
        }
    }

    public void WasteUnit(Unit unit, UnitCardDrop whichDrop)
    {
        index = whichDrop.GetUnitDropIndex();

        if (manageType == ManageType.Team)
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
        else if (manageType == ManageType.Enemy)
        {
            if (unit == null)
                return;

            wasteCount++;
        }     

        if (unit.cardType == CardType.Environment)
        {
            GameObject icon = Instantiate(typeIcons[0], new Vector3(whichDrop.transform.position.x -0.5f + (wasteCount * 0.5f), whichDrop.transform.position.y + 2f, whichDrop.transform.position.z), Quaternion.identity, whichDrop.transform);
            environmentCount[index]++;
        }
        else if (unit.cardType == CardType.Road)
        {
            GameObject icon = Instantiate(typeIcons[1], new Vector3(whichDrop.transform.position.x - 0.5f + (wasteCount * 0.5f), whichDrop.transform.position.y + 2f, whichDrop.transform.position.z), Quaternion.identity, whichDrop.transform);
            roadCount[index]++;
        }
        else if (unit.cardType == CardType.Castle)
        {
            GameObject icon = Instantiate(typeIcons[2], new Vector3(whichDrop.transform.position.x - 0.5f + (wasteCount * 0.5f), whichDrop.transform.position.y + 2f, whichDrop.transform.position.z), Quaternion.identity, whichDrop.transform);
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

        if (manageType == ManageType.Team)
        {
            card.GetComponent<Card>().SetCardTeam(CardTeam.Team);
        }
        else if (manageType == ManageType.Enemy)
        {
            card.GetComponent<Card>().SetCardTeam(CardTeam.Enemy);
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
        CardType cardType = card.GetComponent<Card>().GetCardType();
        CardName cardName = card.GetComponent<Card>().GetCardName();

        if (cardType == CardType.Environment)
        {
            if (cardName == CardName.Desert)
            {
                CardAffect.instance.Desert();
            }
            else if (cardName == CardName.Volcano)
            {
                CardAffect.instance.Volcano();
            }
        }
        else if (cardType == CardType.Road)
        {
            if (cardName == CardName.Walkway)
            {
                CardAffect.instance.Walkway();
            }
            else if (cardName == CardName.Wormhole)
            {
                CardAffect.instance.Wormhole();
            }
        }
        else if (cardType == CardType.Castle)
        {
            if (cardName == CardName.Tax)
            {
                CardAffect.instance.Tax();
            }
            else if (cardName == CardName.Drum)
            {
                CardAffect.instance.Drum();
            }
        }

        currentCardCount--;
        unitGenerator.SetMaxSpawn(+1);
        Destroy(card);             
    }

    public ManageType GetManageType()
    {
        return manageType;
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
}
