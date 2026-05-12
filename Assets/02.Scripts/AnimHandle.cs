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
}
