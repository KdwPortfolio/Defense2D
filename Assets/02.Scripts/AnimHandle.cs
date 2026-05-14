using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimHandle : MonoBehaviour
{
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void UnitDespawn()
    {
        Destroy(this.gameObject);
    }

    public void UnitStopGetHit()
    {
        anim.SetBool("isGetHit", false);
    }

    public void AttackDespawn()
    {
        Destroy(this.gameObject);
    }

    public void MageAttack()
    {
        GameObject target = GetComponent<Unit>().GetTarget();
        Vector3 attackPos = new(target.transform.position.x, target.transform.position.y + 2f, transform.position.z);
    }
}
