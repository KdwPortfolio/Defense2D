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
    private UnitGenerator unitGenerator;

    public ObjectType objectType = ObjectType.None;
    public AttackType attackType = AttackType.None;

    Animator anim;
    Rigidbody2D rb;

    public GameObject[] attackPrefabs;
    GameObject closeTarget;
    GameObject[] targets;

    private float coolTimer = float.MaxValue;

    private int health;
    private int damage;
    private float attackSpeed;
    private float moveSpeed;
    private int knockBackCount;
    private int maxKnockBack;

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
        maxKnockBack = statSO.KnockBackCount;
        knockBackCount = maxKnockBack;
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

        AttackEffect();
    }

    void AttackEffect()
    {
        if (objectType == ObjectType.Team)
        {
            if (attackType == AttackType.Mage)
            {
                Vector3 circlePos = new(transform.position.x, transform.position.y, transform.position.z);
                GameObject circle = Instantiate(attackPrefabs[1], circlePos, Quaternion.identity, gameObject.transform);
                circle.name = $"{gameObject.tag} {gameObject.name}";
            }
            else
            {
                Vector3 attackPos = new(transform.position.x + 1f, transform.position.y + 0.5f, transform.position.z);
                GameObject attack = Instantiate(attackPrefabs[0], attackPos, Quaternion.identity);
                attack.name = $"{gameObject.tag} {gameObject.name}|{"Attack"}|{damage}";
            }
        }
        else if (objectType == ObjectType.Enemy)
        {
            if (attackType == AttackType.Mage)
            {
                Vector3 circlePos = new(transform.position.x, transform.position.y, transform.position.z);
                GameObject circle = Instantiate(attackPrefabs[1], circlePos, Quaternion.identity);
                circle.name = $"{gameObject.tag} {gameObject.name}";
            }
            else
            {
                Vector3 attackPos = new(transform.position.x - 1f, transform.position.y + 0.5f, transform.position.z);
                GameObject attack = Instantiate(attackPrefabs[0], attackPos, Quaternion.identity);
                attack.name = $"{gameObject.tag} {gameObject.name}|{"Attack"}|{damage}";
            }
        }
    }

    public void GetHit(int enemyDamage)
    {
        health -= enemyDamage;
        Debug.Log("[" + gameObject.tag + "]" + "[" + gameObject.name + "] 남은 체력: " + health);

        if (health <= 0 && anim.GetBool("isDie").Equals(false))
        {
            anim.SetBool("isGetHit", true);
            Die();
            return;
        }

        if (maxKnockBack > 0)
        {
            if (health <= statSO.Health * (knockBackCount / maxKnockBack + 1) && knockBackCount > 0)
            {
                rb.AddForce(
                        objectType == ObjectType.Team ?
                        Vector2.left * Time.deltaTime * 300f : Vector2.right * Time.deltaTime * 300f, ForceMode2D.Impulse);

                anim.SetBool("isGetHit", true);
                knockBackCount--;
            }
        }
    }

    void Die()
    {
        if (objectType == ObjectType.Team || objectType == ObjectType.Enemy)
        {
            moveSpeed = 0;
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

    void DistanceEnemy()
    {
        string findTagName = objectType == ObjectType.Team ? "Enemy" : "Team";
        targets = GameObject.FindGameObjectsWithTag(findTagName);

        if (targets.Length == 1)
        {
            Move();
            return;
        }

        float closeDistance = float.MaxValue;

        foreach (GameObject target in targets)
        {
            if (target == null)
                continue;

            float distance = Vector2.Distance(transform.position, target.transform.position);

            if (distance < closeDistance)
            {
                closeDistance = distance;
                closeTarget = target;
            }
        }

        if (closeTarget == null)
        {
            Move();
            return;
        }

        if (closeDistance <= statSO.AttackRange)
        {
            coolTimer += Time.deltaTime;
            moveSpeed = 0f;
         
            if (coolTimer >= attackSpeed)
            {
                Attack();
                coolTimer = 0f;
            }
            else
            {
                anim.SetBool("isAttack", false);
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
                int damage = int.Parse(coll.gameObject.name.Split('|')[2]);
                GetHit(damage);
            }
        }
        else if (objectType == ObjectType.Enemy || objectType == ObjectType.EnemyCastle)
        {
            if (coll.gameObject.CompareTag("TeamAttack"))
            {
                int damage = int.Parse(coll.gameObject.name.Split('|')[2]);
                GetHit(damage);
            }
        }
    }

    public int GetDamage()
    {
        return damage;
    }

    public GameObject GetAttackPrefab(int index)
    {
        return attackPrefabs[index];
    }
}
