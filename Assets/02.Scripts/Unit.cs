using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ObjectType
{
    None, Team, Enemy, TeamCastle, EnemyCastle
}

public class Unit: MonoBehaviour
{
    public StatSO statSO;
    public ObjectType objectType = ObjectType.None;

    public GameObject[] UnitAttack;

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
    }

    void Update()
    {
        DistanceEnemy();
        CoolTime();
    }

    void Move()
    {
        if (statSO.MoveSpeed <= 0)
        {
            return;
        }

        anim.SetBool("isAttack", false);
        anim.SetBool("isMove", true);

        moveSpeed = statSO.MoveSpeed;

        gameObject.transform.Translate(
            objectType == ObjectType.Team ?
            moveSpeed * Time.deltaTime : -moveSpeed * Time.deltaTime, 0, 0);
    }

    void Attack()
    {
        if (statSO.AttackRange <= 0 && statSO.AttackSpeed <= 0)
        {
            return;
        }

        anim.SetBool("isMove", false);
        anim.SetBool("isAttack", true);

        moveSpeed = 0;

        Vector3 unitPos = new Vector3(objectType == ObjectType.Team ? transform.position.x + 0.5f : transform.position.x - 0.5f, transform.position.y, transform.position.z);
        Instantiate(UnitAttack[0], unitPos, Quaternion.identity);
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

        Debug.Log("[" + gameObject.tag + "]" + "[" + gameObject.name + "] 남은 체력: " + health);

        if (health <= 0)
        {
            Die();
        }

        if (health <= statSO.Health / (knockBackCount + 1) && knockBackCount > 0)
        {
            rb.AddForce(
                    objectType == ObjectType.Team ?
                    Vector2.left * Time.deltaTime * 100 : Vector2.right * Time.deltaTime * 100, ForceMode2D.Impulse);

            anim.SetBool("isGetHit", true);
            knockBackCount--;
        }
    }

    void Die()
    {
        if (health <= 0)
        {
            if (objectType == ObjectType.Team || objectType == ObjectType.Enemy)
            {
                anim.SetBool("isDie", true);
            }
            else if (objectType == ObjectType.TeamCastle)
            {
                GameManager.instance.GameOver();
            }
            else if (objectType == ObjectType.EnemyCastle)
            {
                GameManager.instance.GameClear();
            }
        }
    }

    void DistanceEnemy()
    {
        GameObject[] targets = null;

        string findTagName = objectType == ObjectType.Team ? "Enemy" : "Team";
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

        if (objectType == ObjectType.Team || objectType == ObjectType.TeamCastle)
        {
            if (coll.gameObject.CompareTag("EnemyAttack"))
            {
                GetHit(theirManager.GetDamage());
            }
        }
        else if (objectType == ObjectType.Enemy || objectType == ObjectType.EnemyCastle)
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
