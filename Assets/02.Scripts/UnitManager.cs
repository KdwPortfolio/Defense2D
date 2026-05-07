using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UnitManager : MonoBehaviour
{
    public StatSO statSO;

    Animator anim;
    Rigidbody2D rb;

    GameObject firstEnemy;

    bool isKnockBacked;

    float closestPosX;
    static float distance;

    int firstHealth;
    int health;
    int damage;
    float attackSpeed;
    float moveSpeed;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        firstEnemy = GetComponent<GameObject>();

        closestPosX = 12f;

        firstHealth = statSO.health;
        health = statSO.health;
        damage = statSO.damage;
        attackSpeed = statSO.attackSpeed;
        moveSpeed = statSO.moveSpeed;

        Debug.Log("[아군] " + gameObject.name + " 체력: " + health);
    }

    void Update()
    {
        //if (GetDistance() >= 2.0f)
        //{
        //    Move();
        //}
        //else
        //{
        //    Attack();
        //}

        DistanceEnemy();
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

    void GetHit(int enemyDamage)
    {
        health -= enemyDamage;
        Debug.Log(gameObject.name + "체력: " + health);

        if (health <= 0)
        {
            anim.SetBool("isDie", true);
        }

        if (health <= firstHealth * 0.4f && isKnockBacked == false)
        {
            rb.AddForce(Vector2.left * Time.deltaTime * 100, ForceMode2D.Impulse);

            anim.SetBool("isGetHit", true);
            isKnockBacked = true;
        }
    }

    void DistanceEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies.Length == 0)
        {
            return;
        }
        else
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                if (Vector2.Distance(transform.position, enemies[i].transform.position) <= 3.0f)
                {
                    Attack();
                }
                else
                {
                    Move();
                }

                //float posX = enemies[i].gameObject.transform.position.x;

                //if (posX < closestPosX)
                //{
                //    closestPosX = posX;
                //    firstEnemy = enemies[i];
                //}
            }
        }
    }

    public static float GetDistance()
    {
        return distance;
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.gameObject.CompareTag("EnemyAttack").Equals(true))
        {
            GetHit(80);
        }
    }
}
