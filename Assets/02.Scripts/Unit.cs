using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ObjectType
{
    None, Team, Enemy, TeamCastle, EnemyCastle
}

public enum AttackType
{
    None, Warrior, Tank, Archer, Mage, Assassin
}

public class Unit: MonoBehaviour
{
    public StatSO statSO;

    public ObjectType objectType = ObjectType.None;
    public AttackType attackType = AttackType.None;

    Animator anim;
    Rigidbody2D rb;

    public GameObject[] attackPrefabs;

    GameObject target;

    private float coolTimer = float.MaxValue;

    private int health;
    private int damage;
    private float attackSpeed;
    private float moveSpeed;
    private float knockBackCount;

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
        if (statSO.AttackRange <= 0 || statSO.AttackSpeed <= 0)
        {
            return;
        }

        anim.SetBool("isMove", false);
        anim.SetBool("isAttack", true);

        moveSpeed = 0;

        AttackEffect();
    }

    void AttackEffect()
    {
        Vector3 attackPos = attackType == AttackType.Mage ? new(target.transform.position.x, target.transform.position.y + 2f, target.transform.position.z) : new(target.transform.position.x, target.transform.position.y + 2f, target.transform.position.z);
        GameObject attack = Instantiate(attackPrefabs[0], attackPos, Quaternion.identity);
    }

    public void GetHit(int enemyDamage)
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
                GetComponent<GameManager>().GameOver();
            }
            else if (objectType == ObjectType.EnemyCastle)
            {
                GetComponent<GameManager>().GameClear();
            }
        }
    }

    void DistanceEnemy()
    {
        string findTagName = objectType == ObjectType.Team ? "Enemy" : "Team";
        GameObject[] targets = GameObject.FindGameObjectsWithTag(findTagName);

        if (targets == null || targets.Length == 1)
        {
            Move();
            return;
        }

        float closestDistance = float.MaxValue;
        GameObject closestTarget = null;

        foreach (GameObject closeTarget in targets)
        {
            if (closeTarget == null)
                continue;

            float currentDistance = Vector2.Distance(transform.position, closeTarget.transform.position);

            if (currentDistance < closestDistance)
            {
                closestDistance = currentDistance;
                closestTarget = closeTarget;
            }
        }

        target = closestTarget;

        if (target == null)
        {
            Move();
            return;
        }

        if (closestDistance <= statSO.AttackRange)
        {
            anim.SetBool("isMove", false);
            coolTimer += Time.deltaTime;

            if (coolTimer >= attackSpeed)
            {
                Attack();
                coolTimer = 0f;
            }
        }
        else
        {
            Move();
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        Unit target = coll.GetComponent<Unit>();

        if (objectType == ObjectType.Team || objectType == ObjectType.TeamCastle)
        {
            if (coll.gameObject.CompareTag("EnemyAttack"))
            {
                GetHit(target.GetDamage());
            }
        }
        else if (objectType == ObjectType.Enemy || objectType == ObjectType.EnemyCastle)
        {
            if (coll.gameObject.CompareTag("TeamAttack"))
            {
                GetHit(target.GetDamage());
            }
        }
    }

    public int GetDamage()
    {
        return damage;
    }

    public GameObject GetTarget()
    {
        return target;
    }
}
