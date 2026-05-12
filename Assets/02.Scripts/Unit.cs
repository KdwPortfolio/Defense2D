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

    private float distance;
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
        Debug.Log("시작");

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
        //if (statSO.AttackRange <= 0 && statSO.AttackSpeed <= 0)
        //{
        //    return;
        //}

        anim.SetBool("isMove", false);
        anim.SetBool("isAttack", true);

        moveSpeed = 0;

        AttackEffect();
    }

    void AttackEffect()
    {
        Vector3 attackPos = new Vector3(0, 0, 0);

        if (attackType == AttackType.Warrior || attackType == AttackType.Tank || attackType == AttackType.Assassin || attackType == AttackType.Archer)
        {
            attackPos = new Vector3(gameObject.CompareTag("TeamAttack") ? transform.position.x + 0.5f : transform.position.x - 0.5f, transform.position.y, transform.position.z);
        }
        else if (attackType == AttackType.Mage)
        {
            attackPos = new Vector3(target.transform.position.x, target.transform.position.y + 2f, target.transform.position.z);
        }

        GameObject attack = Instantiate(attackPrefabs[0], attackPos, Quaternion.identity);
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
            distance = Vector2.Distance(transform.position, closeTarget.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = closeTarget;
            }
        }
        
        if (closestDistance <= statSO.AttackRange)
        {
            coolTimer += Time.deltaTime;

            if (coolTimer >= attackSpeed)
            {
                Debug.Log(attackSpeed);
                Attack();

                coolTimer = 0;
            }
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

    public GameObject GetTarget()
    {
        return target;
    }
}
