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

    void MageAttack()
    {
        unit = GetComponent<Unit>();

        GameObject mageAttackPrefab = unit.GetAttackPrefab(0);
        int damage = unit.GetDamage();
        Vector3 attackPos = new Vector3(unit.gameObject.transform.position.x, unit.gameObject.transform.position.y + 1f, unit.gameObject.transform.position.z);

        GameObject mageAttack = Instantiate(mageAttackPrefab, attackPos, Quaternion.identity);
        mageAttack.name = $"{gameObject.name}|{"Attack"}|{damage}";
    }
}
