using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum UnitType
{
    None, Team, Enemy
}

public class Unit : MonoBehaviour
{
    public StatSO statSO;
    public UnitType unitType = UnitType.None;

    Animator anim;
    Rigidbody2D rb;
    
    float coolTimer = 0;

    int health;
    int damage;
    float attackSpeed;
    float moveSpeed;
    float knockBackCount;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        health = statSO.Health;
        damage = statSO.Damage;
        attackSpeed = statSO.AttackSpeed;
        moveSpeed = statSO.MoveSpeed;

        Debug.Log("[" + gameObject.tag + "]" + "[" + gameObject.name + "] 체력: " + health);
    }

    void Update()
    {
        DistanceEnemy();
        CoolTime();
    }

    void Move()
    {
        anim.SetBool("isAttack", false);
        anim.SetBool("isMove", true);

        moveSpeed = statSO.MoveSpeed;

        gameObject.transform.Translate( 
            unitType == UnitType.Team ?
            moveSpeed * Time.deltaTime : -moveSpeed * Time.deltaTime, 0, 0);
    }

    void Attack()
    {
        anim.SetBool("isMove", false);
        anim.SetBool("isAttack", true);

        moveSpeed = 0;
    }

    void CoolTime()
    {
        if (anim.GetBool("isAttack"))
        {
            coolTimer += Time.deltaTime;

            if (coolTimer >= attackSpeed)
            {
                Attack();
            }
        }
    }

    void GetHit(int enemyDamage)
    {
        health -= enemyDamage;

        Debug.Log("[" + gameObject.tag + "]" + "[" + gameObject.name + "] 체력: " + health);

        if (health <= 0)
        {
            anim.SetBool("isDie", true);
        }

        if (health <= statSO.Health / (knockBackCount + 1) &&  knockBackCount > 0)
        {
            rb.AddForce(
                    unitType == UnitType.Team ?
                    Vector2.left * Time.deltaTime * 100 : Vector2.right * Time.deltaTime * 100, ForceMode2D.Impulse);

            anim.SetBool("isGetHit", true);
            knockBackCount--;
        }
    }

    void DistanceEnemy()
    {
        GameObject[] targets = null;

        string findTagName = unitType == UnitType.Team ? "Enemy" : "Team";
        targets = GameObject.FindGameObjectsWithTag(findTagName);

        if (targets == null || targets.Length == 0)
        {
            return;
        }

        float closestDistance = float.MaxValue;

        foreach (var closeTarget in targets)
        {
            float distance = Vector2.Distance(transform.position, closeTarget.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
            }
        }
        
        if (closestDistance <= statSO.AttackRange)
        {
            Attack();
        }
        else
        {
            Move();
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        Unit theirManager = coll.GetComponent<Unit>();

        if (unitType == UnitType.Team)
        {
            if (coll.gameObject.CompareTag("EnemyAttack"))
            {
                GetHit(theirManager.GetDamage());
            }
        }
        else if (unitType == UnitType.Enemy)
        {
            if (coll.gameObject.CompareTag("TeamAttack"))
            {
                GetHit(theirManager.GetDamage());
            }
        }
    }

    public int GetDamage()
    {
        return damage;
    }
}
