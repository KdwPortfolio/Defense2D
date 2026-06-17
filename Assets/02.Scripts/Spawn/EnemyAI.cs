using System.Collections.Generic;
using UnityEngine;

public enum UseType
{
    None, First, Later, Clash
}

public class EnemyAI : MonoBehaviour
{
    UnitManager unitManager;
    CardManager cardManager;

    [SerializeField] UnitDrop unitDrop;

    List<CardType> typeList = new List<CardType>();

    UseType useType;

    CardType topType;
    CardType middleType;
    CardType bottomType;

    Unit selectedUnit;

    int wasteCount = 0;
    int environmentCount = 0;
    int roadCount = 0;
    int castleCount = 0;   

    float timer = 0;

    void Start()
    {
        unitManager = UnitManager.instance;
        cardManager = CardManager.instance;

        useType = UseType.None;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 5.0f)
        {
            timer = 0f;

            CheckEnemyUnits();
        }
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

        PickTheWaste();
    }


    void PickTheWaste()
    {
        int totalCount = environmentCount + roadCount + castleCount;

        if (totalCount <= 0)
            return;

        int rand = Random.Range(0, totalCount);

        if (rand < environmentCount)
        {
            RandomUnitMove(CardType.Environment);
        }
        else if (rand < environmentCount + roadCount)
        {
            RandomUnitMove(CardType.Road);
        }
        else
        {
            RandomUnitMove(CardType.Castle);
        }

        if (wasteCount >= 3)
        {
            //
        }
    }

    void RandomUnitMove(CardType type)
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

        int rand = Random.Range(0, unitList.Count);
        selectedUnit = unitList[rand];

        selectedUnit.transform.position = Vector3.Lerp(
            selectedUnit.transform.position,
            unitDrop.transform.position,
            Time.deltaTime * 2f
        );

        wasteCount++;

        Debug.Log(type + " 타입 이동");
    }
}

// 먼저 쓰는건 가지고 있는 카드들 중 랜덤
// 동시에 쓰는건 낮은 확률
// 늦게 쓰는건 팀 유닛 타입별로 유리한거 판단
