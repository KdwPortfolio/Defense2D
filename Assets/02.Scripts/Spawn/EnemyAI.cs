using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public enum UseType
{
    None, First, Later, Clash
}

public class EnemyAI : MonoBehaviour
{
    UnitManager unitManager;

    [SerializeField] CardManager enemyCardManager;
    [SerializeField] UnitCardDrop unitDrop;

    private Dictionary<CardType, Unit> enemylist = new Dictionary<CardType, Unit>();

    UseType useType;

    [SerializeField] Transform enviornmentPanel;
    [SerializeField] Transform roadPanel;
    [SerializeField] Transform castlePanel;

    [SerializeField] GameObject[] enviornmentCardPrefab;
    [SerializeField] GameObject[] roadCardPrefab;
    [SerializeField] GameObject[] castleCardPrefab;

    [SerializeField] private Sprite cardBack;

    int wasteCount = 0;

    int environmentCount = 0;
    int roadCount = 0;
    int castleCount = 0;

    int max = 0;
    int middle = 0;
    int min = 0;

    float timer = 0;

    void Start()
    {
        unitManager = UnitManager.instance;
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

    private void CheckEnemyUnits()
    {
        List<Unit> units = unitManager.GetUnitLists();

        foreach (Unit unit in units)
        {
            if (unit.GetTeamType() == TeamType.Enemy)
            {
                if (unit.GetCardType() == CardType.Environment)
                {
                    enemylist.Add(CardType.Environment, unit);
                    environmentCount++;
                    Debug.Log("환경 타입 추가");
                }
                else if (unit.GetCardType() == CardType.Road)
                {
                    enemylist.Add(CardType.Road, unit);
                    roadCount++;
                    Debug.Log("길 타입 추가");
                }
                else if (unit.GetCardType() == CardType.Castle)
                {
                    enemylist.Add(CardType.Castle, unit);
                    castleCount++;
                    Debug.Log("성 타입 추가");
                }
            }
        }

        CheckTheTypes();
    }

    private void CheckTheTypes()
    {
        if (environmentCount >= roadCount && environmentCount >= castleCount)
        {
            max = environmentCount;
            middle = Mathf.Max(roadCount, castleCount);
            min = Mathf.Min(roadCount, castleCount);
            Debug.Log("환경 타입이 가장 많음");
        }
        else if (roadCount >= environmentCount && roadCount >= castleCount)
        {
            max = roadCount;
            middle = Mathf.Max(environmentCount, castleCount);
            min = Mathf.Min(environmentCount, castleCount);
            Debug.Log("길 타입이 가장 많음");
        }
        else
        {
            max = castleCount;
            middle = Mathf.Max(environmentCount, roadCount);
            min = Mathf.Min(environmentCount, roadCount);
            Debug.Log("성 타입이 가장 많음");
        }

        PickTheWaste();
    }


    private void PickTheWaste()
    {
        if (enemylist.Count == 0)
            return;

        int rand = Random.Range(1, enemylist.Count + 1);

        if (rand <= max)
        {
            if (enemylist.TryGetValue(CardType.Environment, out Unit unit))
            {
                unit.transform.position = Vector3.MoveTowards(unit.transform.position, unitDrop.transform.position, 0.2f);
                Debug.Log("환경 타입 이동");
                wasteCount++;
            }
            else
            {
                Debug.Log("다시 찾기");
                PickTheWaste();
            }
        }
        else if (rand < max + middle && rand > max)
        {
            if (enemylist.TryGetValue(CardType.Road, out Unit unit))
            {
                unit.transform.position = Vector3.MoveTowards(unit.transform.position, unitDrop.transform.position, 0.2f);
                Debug.Log("길 타입 이동");
                wasteCount++;
            }
            else
            {
                Debug.Log("다시 찾기");
                PickTheWaste();
            }
        }
        else if (rand < max + middle + min && rand > max + middle)
        {
            if (enemylist.TryGetValue(CardType.Castle, out Unit unit))
            {
                unit.transform.position = Vector3.MoveTowards(unit.transform.position, unitDrop.transform.position, 0.2f);
                Debug.Log("성 타입 이동");
                wasteCount++;
            }
            else
            {
                Debug.Log("다시 찾기");
                PickTheWaste();
            }
        }

        if (wasteCount >= 3)
        {
            enemyCardManager.MakeCard(environmentCount, roadCount, castleCount, unitDrop);
        }
    }


    // 먼저 쓰는건 가지고 있는 카드들 중 랜덤
    // 동시에 쓰는건 낮은 확률
    // 늦게 쓰는건 팀 유닛 타입별로 유리한거 판단
}
