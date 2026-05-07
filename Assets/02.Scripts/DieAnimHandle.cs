using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DieAnimHandle : MonoBehaviour
{
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void Despawn()
    {
        Destroy(this.gameObject);
    }

    public void StopGetHit()
    {
        anim.SetBool("isGetHit", false);
    }
}
