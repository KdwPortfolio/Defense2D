using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Collections;

public enum UseType
{
    None, First, Later, Clash
}

public class EnemyAI : MonoBehaviour
{
    public static EnemyAI instance;

    UnitManager unitManager;
    [SerializeField] CardManager teamCardManager;
    [SerializeField] CardManager enemyCardManager;
    [SerializeField] UnitDrop enemyUnitDrop;

    [SerializeField] TextMeshProUGUI cardCountTxt;

    List<CardType> typeList = new List<CardType>();

    UseType useType = UseType.None;

    Unit selectedUnit;

    int wasteCount = 0;
    int environmentCount = 0;
    int roadCount = 0;
    int castleCount = 0;   

    float checktimer = 0f;
    float lerpTimer = 0f;
    float maxLerpTime = 2f;

    bool isCanMove = false;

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
        unitManager = UnitManager.instance;
    }

    void Update()
    {
        if (enemyCardManager.GetCurrentCardCount() > 1)
        {
            CheckUseCard();
        }

        checktimer += Time.deltaTime;

        if (checktimer >= 5.0f)
        {
            checktimer = 0f;

            CheckEnemyUnits();
        }

        if (selectedUnit == null || enemyUnitDrop == null)
            return;

        if (isCanMove)
            RandomUnitMove(selectedUnit, enemyUnitDrop);
    }

    void CheckEnemyUnits()
    {
        List<Unit> units = unitManager.GetUnitLists();

        foreach (Unit unit in units)
        {
            if (unit.GetTeamType() == TeamType.Enemy)
            {
                if (unit.GetCardType() == CardType.Environment)
                {               
                    environmentCount++;
                    Debug.Log("환경 타입 추가");
                }
                else if (unit.GetCardType() == CardType.Road)
                {
                    roadCount++;
                    Debug.Log("길 타입 추가");
                }
                else if (unit.GetCardType() == CardType.Castle)
                {
                    castleCount++;
                    Debug.Log("성 타입 추가");
                }

                typeList.Add(unit.GetCardType());
            }
        }

        if (typeList.Count < 3)
            return;

        if (environmentCount >= roadCount && environmentCount >= castleCount)
            RandomUnitPick(CardType.Environment);
        else if (roadCount >= environmentCount && roadCount >= castleCount)
            RandomUnitPick(CardType.Road);
        else if (castleCount >= environmentCount && castleCount >= roadCount)
            RandomUnitPick(CardType.Castle);
    }


    void RandomUnitPick(CardType type)
    {
        List<Unit> unitList = new List<Unit>();
        List<Unit> units = unitManager.GetUnitLists();

        foreach (Unit unit in units)
        {
            if (unit == null)
                continue;

            if (unit.GetTeamType() != TeamType.Enemy)
                continue;

            if (unit.GetCardType() != type)
                continue;

            unitList.Add(unit);
        }

        if (unitList.Count == 0)
            return;

        float xPos = float.MinValue;

        foreach (Unit unit in unitList)
        {
            if (unit.gameObject.transform.position.x > xPos)
            {
                xPos = unit.gameObject.transform.position.x;
                selectedUnit = unit;
            }    
        }

        isCanMove = true;
        typeList.Remove(type);

        Debug.Log(type + " 타입 이동");
    }

    void RandomUnitMove(Unit selectedUnit, UnitDrop unitDrop)
    {
        lerpTimer += Time.deltaTime;

        Vector3 distance = unitDrop.transform.position - selectedUnit.transform.position;
        float remainDistance = distance.magnitude;
        float remainTime = maxLerpTime - lerpTimer;

        selectedUnit.transform.position = Vector3.Lerp(
                    selectedUnit.transform.position,
                    unitDrop.transform.position,
                    (remainDistance / remainTime) * Time.deltaTime);

        if (remainDistance < 0.01f)
        {
            selectedUnit.transform.position = unitDrop.transform.position;
        }
    }

    void CheckUseCard()
    {
        StartCoroutine(DelayCheck());
    }

    IEnumerator DelayCheck()
    {
        float delay = Random.Range(5f, 10f);

        yield return new WaitForSeconds(delay);

        if (teamCardManager.GetRecentCardType() == CardType.None)
            useType = UseType.First;
        else if (teamCardManager.GetRecentCardType() != CardType.None)
            useType = UseType.Later;

        if (useType == UseType.First)
        {
            GameObject card = enemyUnitDrop.transform.GetChild(0).gameObject;
            enemyCardManager.UseCard(card);
        }
        else if (useType == UseType.Later)
        {
            for (int i = 0; i < enemyUnitDrop.transform.childCount; i++)
            {
                GameObject card = enemyUnitDrop.transform.GetChild(i).gameObject;

                if (card.GetComponent<Card>().GetCardType() == enemyCardManager.GetRecentCardType())
                {
                    enemyCardManager.UseCard(card);
                }
            }
        }
        else if (useType == UseType.Clash)
        {
            //
        }
    }

    public void SetWasteCount(int add)
    {
        if (wasteCount < 0)
            wasteCount = 0;

        wasteCount += add;
        cardCountTxt.text = wasteCount + "/3";
        isCanMove = false;
    }

    public void RemoveTypeList(Unit unit)
    {
        typeList.Remove(unit.GetCardType());
    }
}



// 먼저 쓰는건 가지고 있는 카드들 중 랜덤
// 동시에 쓰는건 낮은 확률
// 늦게 쓰는건 팀 유닛 타입별로 유리한거 판단
