using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public enum UseType
{
    None, First, Later, Clash
}

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private CardManager cardManager;

    private UnitCardDrop unitDrop;
    [SerializeField] private UnitCardDrop[] unitDropTransforms;

    private Dictionary<CardType, Unit> enemylist = new Dictionary<CardType, Unit>();

    private UseType useType;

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

    float timer = 0;

    void Start()
    {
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
        List<Unit> units = UnitManager.instance.GetUnitLists();

        foreach (Unit unit in units)
        {
            if (unit.GetTeamType() == TeamType.Enemy)
            {
                if (unit.GetCardType() == CardType.Environment)
                {
                    enemylist.Add(CardType.Environment, unit);
                    environmentCount++;
                }
                else if (unit.GetCardType() == CardType.Road)
                {
                    enemylist.Add(CardType.Road, unit);
                    roadCount++;
                }
                else if (unit.GetCardType() == CardType.Castle)
                {
                    enemylist.Add(CardType.Castle, unit);
                    castleCount++;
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

        PickTheWaste();
    }

    private void FindEmptySlot()
    {
        for (int i = 0; i < unitDropTransforms.Length; i++)
        {
            if (unitDropTransforms[i].gameObject.transform.childCount == 0 || !unitDropTransforms[i].gameObject.transform.GetChild(0).GetComponent<Card>())
            {
                unitDrop = unitDropTransforms[i];
            }
        }
    }

    private void PickTheWaste()
    {
        if (enemylist.Count == 0)
            return;

        FindEmptySlot();

        int rand = Random.Range(1, enemylist.Count);

        if (rand <= max)
        {
            if (enemylist.TryGetValue(CardType.Environment, out Unit unit))
            {
                unit.transform.position = Vector3.MoveTowards(unit.transform.position, unitDrop.transform.position, 0.1f);
            }
            else
            {
                PickTheWaste();
            }
        }
        else if (rand < middle)
        {
            if (enemylist.TryGetValue(CardType.Environment, out Unit unit))
            {
                unit.transform.position = Vector3.MoveTowards(unit.transform.position, unitDrop.transform.position, 0.1f);
            }
            else
            {
                PickTheWaste();
            }
        }
        else if (rand < min)
        {
            if (enemylist.TryGetValue(CardType.Environment, out Unit unit))
            {
                unit.transform.position = Vector3.MoveTowards(unit.transform.position, unitDrop.transform.position, 0.1f);
            }
            else
            {
                PickTheWaste();
            }
        }
    }

    // 먼저 쓰는건 가지고 있는 카드들 중 랜덤
    // 동시에 쓰는건 낮은 확률
    // 늦게 쓰는건 팀 유닛 타입별로 유리한거 판단
}
