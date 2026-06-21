using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    TeamType teamType;

    List<GameObject> targetList;

    int damage;

    void Start()
    {
        teamType = gameObject.transform.parent.GetComponent<Unit>().GetTeamType();
        Debug.Log(teamType);

        targetList = new List<GameObject>();
        damage = gameObject.transform.parent.GetComponent<Unit>().GetDamage();
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (!coll.GetComponent<Unit>() && !coll.GetComponent<Castle>())
            return;

        if (coll.TryGetComponent<Unit>(out Unit unit))
            if (unit.GetTeamType() == teamType)
                return;

        if (coll.TryGetComponent<Castle>(out Castle castle))
            if (castle.GetTeamType() == teamType)
                return;

        Unit parentUnit = transform.parent.GetComponent<Unit>();

        if (parentUnit.GetAttackType() == AttackType.Single)
        {
            if (targetList.Count > 1)
                return;

            if (coll.gameObject.TryGetComponent<Unit>(out Unit u))
            {
                targetList.Add(u.gameObject);
            }
            else if (coll.gameObject.TryGetComponent<Castle>(out Castle c) && !coll.gameObject.TryGetComponent<Unit>(out Unit u2))
            {
                targetList.Add(c.gameObject);
            }
        }
        else if (parentUnit.GetAttackType() == AttackType.Multiple || parentUnit.GetAttackType() == AttackType.ChargeMultiple)
        {
            targetList.Add(coll.gameObject);
        }

        Damage(targetList);
    }

    private void Damage(List<GameObject> targetList)
    {
        if (targetList.Count == 0)
            return;

        foreach (GameObject target in targetList)
        {
            if (target.TryGetComponent<Unit>(out Unit u))
            {
                u.GetHit(damage);
            }
            else if (target.TryGetComponent<Castle>(out Castle c))
            {
                c.DecreaseHp(damage);
            }
        }

        targetList.Clear();
    }
}
