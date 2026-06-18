using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum UseType
{
    None, First, Later, Clash
}

public class EnemyAI : MonoBehaviour
{
    UnitManager unitManager;
    [SerializeField] UnitDrop unitDrop;

    [SerializeField] TextMeshProUGUI cardCountTxt;

    List<CardType> typeList = new List<CardType>();

    UseType useType;

    Unit selectedUnit;

    int wasteCount = 0;
    int environmentCount = 0;
    int roadCount = 0;
    int castleCount = 0;   

    float checktimer = 0f;
    float lerpTimer = 0f;
    float maxLerpTime = 2f;

    bool isCanMove = false;

    void Start()
    {
        unitManager = UnitManager.instance;

        useType = UseType.None;
    }

    void Update()
    {
        checktimer += Time.deltaTime;

        if (checktimer >= 5.0f)
        {
            checktimer = 0f;

            CheckEnemyUnits();
        }

        if (selectedUnit == null || unitDrop == null)
            return;

        if (isCanMove)
            RandomUnitMove(selectedUnit, unitDrop);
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
            RandomUnitPick(CardType.Environment);
        }
        else if (rand < environmentCount + roadCount)
        {
            RandomUnitPick(CardType.Road);
        }
        else
        {
            RandomUnitPick(CardType.Castle);
        }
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

        int rand = Random.Range(0, unitList.Count);
        selectedUnit = unitList[rand];
 
        selectedUnit.transform.position = Vector3.Lerp(
            selectedUnit.transform.position,
            unitDrop.transform.position,
            Time.deltaTime * 2f
        );
      
        isCanMove = true;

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
            wasteCount++;
            cardCountTxt.text = wasteCount + "/ 3";
            isCanMove = false;
        }
    }
}



// 먼저 쓰는건 가지고 있는 카드들 중 랜덤
// 동시에 쓰는건 낮은 확률
// 늦게 쓰는건 팀 유닛 타입별로 유리한거 판단
