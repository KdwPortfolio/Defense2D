using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UnitManager : MonoBehaviour
{
    public StatSO statSO;

    Rigidbody2D rb;
    Animator anim;

    List<Collider2D> target;
    bool isBlocked => target.Count > 0;

    int firstHealth;
    int health;
    int damage;
    float attackSpeed;
    float moveSpeed;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        target = new List<Collider2D>();

        firstHealth = statSO.health;
        health = statSO.health;
        damage = statSO.damage;
        attackSpeed = statSO.attackSpeed;
        moveSpeed = statSO.moveSpeed;
    }

    void Update()
    {
        if (isBlocked == false)
        {
            Move();
        }

    }

    void Move()
    {
        anim.SetBool("isAttack", false);
        anim.SetBool("isMove", true);

        moveSpeed = statSO.moveSpeed;
        gameObject.transform.Translate(moveSpeed * Time.deltaTime, 0, 0);
    }

    void Attack()
    {
        anim.SetBool("isMove", false);

        moveSpeed = 0;
        anim.SetBool("isAttack", true);
    }

    public void GetHit(int enemyDamage)
    {
        health -= enemyDamage;

        if (health <= firstHealth * 0.4f)
        {
            anim.SetBool("isGetHit", true);
        }
    }

    void Die()
    {
        anim.SetBool("isDie", true);
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.gameObject.CompareTag("Enemy").Equals(false))
        {
            return;
        }

        if (target.Contains(coll).Equals(false))
        {
            target.Add(coll);
        }

        Attack();
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (coll.gameObject.CompareTag("Enemy").Equals(false))
        {
            return;
        }

        if (target.Contains(coll).Equals(true))
        {
            target.Remove(coll);
        }

        if (target.Count == 0)
        {
            Move();
        }
    }
}
