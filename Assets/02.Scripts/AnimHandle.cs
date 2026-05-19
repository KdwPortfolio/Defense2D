using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimHandle : MonoBehaviour
{
    Unit unit;
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Despawn()
    {
        Destroy(gameObject);
    }

    void UnitStopGetHit()
    {
        anim.SetBool("isGetHit", false);
    }

    public void SetUnit(Unit u)
    {
        unit = u;
    }

    void MageAttack()
    {
        GameObject closeTarget = unit.GetCloseTarget();
        GameObject mageAttackPrefab = unit.GetAttackPrefab(0);
        int damage = unit.GetDamage();

        Vector3 attackPos = new Vector3(closeTarget.transform.position.x, closeTarget.transform.position.y + 2.5f, closeTarget.transform.position.z);
        GameObject mageAttack = Instantiate(mageAttackPrefab, attackPos, Quaternion.identity);
        mageAttack.name = $"{gameObject.name}|{"Attack"}|{damage}";
    }
}
