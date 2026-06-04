using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private List<Unit> enemylist;
    [SerializeField] private UnitGenerator enemyGen;

    private GameObject[] currentCards;

    [SerializeField] private Transform enviornmentPanel;
    [SerializeField] private Transform roadPanel;
    [SerializeField] private Transform castlePanel;

    [SerializeField] private GameObject[] enviornmentCards;
    [SerializeField] private GameObject[] roadCards;
    [SerializeField] private GameObject[] castleCards;

    [SerializeField] private Sprite cardBack;

    int environmentCount = 0;
    int roadCount = 0;
    int castleCount = 0;

    int max = 0;
    int middle = 0;
    int min = 0;

    void Update()
    {
        
    }

    private void CheckEnemyUnits()
    {
        List<Unit> units = UnitManager.instance.GetUnitLists();

        foreach (Unit unit in units)
        {
            if (unit.GetTeamType() == TeamType.Enemy)
            {
                if (unit.GetCardType() == CardType.Environment)
                {
                    environmentCount++;
                }
                else if (unit.GetCardType() == CardType.Road)
                {
                    roadCount++;
                }
                else if (unit.GetCardType() == CardType.Castle)
                {
                    castleCount++;
                }

                enemylist.Add(unit);
            }
        }
    }

    private void ChooseEnemyCardType()
    {
        if (environmentCount >= roadCount && environmentCount >= castleCount)
        {
            max = environmentCount;
            middle = Mathf.Max(roadCount, castleCount);
            min = Mathf.Min(roadCount, castleCount);
        }
        else if (roadCount >= environmentCount && roadCount >= castleCount)
        {
            max = roadCount;
            middle = Mathf.Max(environmentCount, castleCount);
            min = Mathf.Min(environmentCount, castleCount);
        }
        else
        {
            max = castleCount;
            middle = Mathf.Max(environmentCount, roadCount);
            min = Mathf.Min(environmentCount, roadCount);
        }

        int rand = Random.Range(1, enemylist.Count);

        if (rand <= max)
        {
            if (max == environmentCount)
            {
                int num = Random.Range(0, enviornmentCards.Length);
                MakeEnemyCard(enviornmentCards[num]);
            }
            else if (max == roadCount)
            {
                int num = Random.Range(0, roadCards.Length);
                MakeEnemyCard(roadCards[num]);
            }
            else if (max == castleCount)
            {
                int num = Random.Range(0, castleCards.Length);
                MakeEnemyCard(castleCards[num]);
            }
        }
        else if (rand < middle)
        {
            if (middle == environmentCount)
            {
                int num = Random.Range(0, enviornmentCards.Length);
                MakeEnemyCard(enviornmentCards[num]);
            }
            else if (middle == roadCount)
            {
                int num = Random.Range(0, roadCards.Length);
                MakeEnemyCard(roadCards[num]);
            }
            else if (middle == castleCount)
            {
                int num = Random.Range(0, castleCards.Length);
                MakeEnemyCard(castleCards[num]);
            }
        }
        else if (rand < min)
        {
            if (min == environmentCount)
            {
                int num = Random.Range(0, enviornmentCards.Length);
                MakeEnemyCard(enviornmentCards[num]);
            }
            else if (min == roadCount)
            {
                int num = Random.Range(0, roadCards.Length);
                MakeEnemyCard(roadCards[num]);
            }
            else if (min == castleCount)
            {
                int num = Random.Range(0, castleCards.Length);
                MakeEnemyCard(castleCards[num]);
            }
        }
    }

    private void MakeEnemyCard(GameObject obj)
    {
        currentCards[currentCards.Length] = Instantiate(obj, transform);
        currentCards[currentCards.Length].GetComponent<SpriteRenderer>().sprite = cardBack;
        enemyGen.SetMaxSpawn(-3);
    }

    public void UseCard(GameObject card)
    {
        // 먼저 쓰는건 가지고 있는 카드들 중 랜덤
        // 동시에 쓰는건 낮은 확률
        // 늦게 쓰는건 팀 유닛 타입별로 유리한거 판단

        Destroy(currentCards[0]);
        enemyGen.SetMaxSpawn(+3);
    }
}
