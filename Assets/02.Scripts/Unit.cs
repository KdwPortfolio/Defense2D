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

        AttackEffect();
    }

    void AttackEffect()
    {
        GameObject attack = null;
        Vector3 attackPos = new Vector3(0, 0, 0);

        if (objectType == ObjectType.Team)
        {
            if (attackType == AttackType.Mage)
            {
                Vector3 circlePos = new(transform.position.x, transform.position.y - 1f, transform.position.z);
                GameObject circle = Instantiate(attackPrefabs[1], circlePos, Quaternion.identity);

                attackPos = new(target.transform.position.x, target.transform.position.y + 2f, transform.position.z);
                attack = Instantiate(attackPrefabs[0], attackPos, Quaternion.identity);
                attack.name = $"{gameObject.name}|{"Attack"}|{damage}";
            }
            else
            {
                attackPos = new(transform.position.x + 1f, transform.position.y + 0.5f, transform.position.z);
                attack = Instantiate(attackPrefabs[0], attackPos, Quaternion.identity);
                attack.name = $"{gameObject.name}|{"Attack"}|{damage}";
            }
        }
    }

    public void GetHit(int enemyDamage)
    {
        health -= enemyDamage;
        Debug.Log("[" + gameObject.tag + "]" + "[" + gameObject.name + "] 남은 체력: " + health);

        if (health <= 0 && anim.GetBool("isDie").Equals(false))
        {
            Die();
            return;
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

    void DistanceEnemy()
    {
        string findTagName = objectType == ObjectType.Team ? "Enemy" : "Team";
        GameObject[] targets = GameObject.FindGameObjectsWithTag(findTagName);

        if (targets == null || targets.Length <= 1)
        {
            Move();
            return;
        }

        float closeDistance = 100f;

        GameObject closeTarget = null;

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
                int dmg = int.Parse(coll.gameObject.name.Split('|')[2]);
                GetHit(dmg);
            }
        }
        else if (objectType == ObjectType.Enemy || objectType == ObjectType.EnemyCastle)
        {
            if (coll.gameObject.CompareTag("TeamAttack"))
            {
                int dmg = int.Parse(coll.gameObject.name.Split('|')[2]);
                GetHit(dmg);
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
