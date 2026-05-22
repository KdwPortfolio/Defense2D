using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public enum HitType
{
    None, Single, Multiple
}

public class Hit : MonoBehaviour
{
    [SerializeField] private HitType hitType;
    private TeamType teamType;

    private HashSet<GameObject> targets;

    private int damage;

    void Start()
    {
        targets = new HashSet<GameObject>();
    }

    public void SetDamage(TeamType team, int dmg)
    {
        teamType = team;
        damage = dmg;
    }

    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (!coll.GetComponent<TeamCheck>())
            return;

        if (teamType == TeamType.Team)
        {
            if (coll.GetComponent<TeamCheck>().TeamType != TeamType.Enemy)
                return;
        }
        else if (teamType == TeamType.Enemy)
        {
            if (coll.GetComponent<TeamCheck>().TeamType != TeamType.Team)
                return;
        }

        Unit targetUnit = coll.GetComponent<Unit>();
        Castle targetCastle = coll.GetComponent<Castle>();

        if (targetUnit == null && targetCastle == null)
            return;

        if (hitType == HitType.Single)
        {
            GameObject closeTarget = GetComponentInParent<Unit>().GetCloseTarget();
            targets.Add(closeTarget);
        }
        else if (hitType == HitType.Multiple)
        {
            if (targetUnit != null)
                targets.Add(targetUnit.gameObject);
            else if (targetCastle != null)
                targets.Add(targetCastle.gameObject);
        }

        Damage(targetUnit, targetCastle);
    }

    private void Damage(Unit targetUnit, Castle targetCastle)
    {
        if (targetUnit != null)
        {
            targetUnit.GetComponent<Unit>().GetHit(damage);
            Debug.Log(targetUnit.name + "에게 공격으로 " + damage + " 데미지");
        }
        else if (targetCastle != null)
        {
            targetCastle.GetComponent<Castle>().GetHit(damage);
            Debug.Log(targetCastle.name + "에게 공격으로 " + damage + " 데미지");
        }
    }
}
