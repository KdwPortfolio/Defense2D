
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum TeamType
{
    None, Team, Enemy
}

public enum AttackType
{
    None, Single, Multiple, ChargeMultiple 
}

public enum CardType
{
    None, Environment, Road, Castle
}

public class Unit: MonoBehaviour
{
    UnitGenerator unitGenerator;
    UnitManager unitManager;

    [SerializeField] TeamType teamType;
    [SerializeField] AttackType attackType;
    [SerializeField] CardType cardType;
    StatSO statSO;

    Animator anim;
    Rigidbody2D rb;

    GameObject targetCastle;
    [SerializeField] GameObject[] attackPrefabs;
    GameObject closeTarget;

    SpriteRenderer spriteRend;
    Color ogColor;

    Vector2 mousePos;
    Vector2 ogPos;
    bool isDrag;    

    float coolTimer = float.MaxValue;

    int health;
    int damage;
    float range;
    float attackSpeed;
    float moveSpeed;
    int knockBackCount;
    int maxKnockBack;
    int goldDrop;

    bool isStop;
    bool isForceKnocked;
    bool isDead;


    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        unitManager = UnitManager.instance;
        GameObject[] bothCastle = GameObject.FindGameObjectsWithTag("Castle");

        foreach (GameObject castle in bothCastle)
        {
            if (castle.GetComponent<Castle>().GetTeamType() != this.GetTeamType())
            {
                targetCastle = castle;
            }
        }    

        health = statSO.Health;
        damage = statSO.Damage;
        range = statSO.Range;
        attackSpeed = statSO.AttackSpeed;
        moveSpeed = statSO.MoveSpeed;
        knockBackCount = statSO.KnockBackCount;
        maxKnockBack = knockBackCount;
        goldDrop = statSO.GoldDrop;
        ogColor = spriteRend.color;
    }

    void Update()
    {
        DistanceEnemy();
    }

    void Move()
    {     
        if (isDrag)
            return;

        if (statSO.MoveSpeed <= 0)
            return;

        anim.SetBool("isAttack", false);
        anim.SetBool("isGetHit", false);
        anim.SetBool("isMove", true);

        if (isStop)
            return;

        gameObject.transform.Translate(
           teamType == TeamType.Team ?
           moveSpeed * Time.deltaTime : -moveSpeed * Time.deltaTime, 0, 0);
    }

    void Attack()
    {
        if (isDrag)
            return;

        if (attackType == AttackType.Single || attackType == AttackType.Multiple)
        {
            Vector3 attackPos = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
            GameObject attack = Instantiate(attackPrefabs[0], attackPos, Quaternion.identity, gameObject.transform);
        }
        else if (attackType == AttackType.ChargeMultiple)
        {
            StartCoroutine(ChargeAttack());
        }        
    }

    public void GetHit(int enemyDamage)
    {
        if (isDrag)
            return;

        health -= enemyDamage;

        if (health <= 0)
        {          
            Die();
            return;
        }

        if (maxKnockBack > 0)
        {
            if (health <= statSO.Health * (knockBackCount / maxKnockBack + 1) && knockBackCount > 0)
            {
                rb.AddForce(
                        teamType == TeamType.Team ?
                        Vector2.left * 8f : Vector2.right * 8f, ForceMode2D.Impulse);

                anim.SetBool("isGetHit", true);
                knockBackCount--;
            }
        }
    }

    void Die()
    {
        if (teamType == TeamType.None)
            return;

        if (isDead)
            return;

        gameObject.tag = "Untagged";
        isStop = true;

        anim.SetBool("isMove", false);
        anim.SetBool("isAttack", false);
        anim.SetBool("isGetHit", true);
        anim.SetBool("isDie", true);

        if (attackType == AttackType.ChargeMultiple)
        {
            StartCoroutine(ChargeAttack());
        }

        if (teamType == TeamType.Enemy && goldDrop > 0)
        {
            GameManager.instance.SetGold(goldDrop);
        }

        isDead = true;
    }

    void DistanceEnemy()
    {
        if (isDrag)
            return;

        List<Unit> unitList = unitManager.GetUnitLists();
        
        float closeDistance = float.MaxValue;
        closeTarget = null;

        foreach (Unit targetUnit in unitList)
        {
            if (targetUnit == null || targetUnit.GetTeamType() == GetTeamType())
                continue;
            
            if (targetUnit == null || targetUnit.GetIsDrag())
                continue;

            float distanceToEnemy = Vector2.Distance(transform.position, targetUnit.transform.position);
            float distanceToCastle = Vector2.Distance(transform.position, targetCastle.transform.position);

            if (distanceToEnemy < closeDistance)
            {
                closeDistance = distanceToEnemy;
                closeTarget = targetUnit.gameObject;
            }
            else if (distanceToCastle < closeDistance)
            {
                closeDistance = distanceToCastle;
                closeTarget = targetCastle.gameObject;
            }
        }

        if (closeTarget == null)
        {
            Move();
            return;
        }

        if (closeDistance <= range)
        {
            anim.SetBool("isMove", false);
            isStop = true;

            coolTimer += Time.deltaTime;

            if (coolTimer >= attackSpeed)
            {
                anim.SetBool("isAttack", true);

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
            isStop = false;
            Move();
            return;
        }
    }

    void OnEnable()
    {
        unitManager.AddList(this);
    }

    void OnDisable()
    {
        unitManager.RemoveList(this);
    }

    void OnMouseDown()
    {
        if (teamType != TeamType.Team)
            return;

        ogPos = gameObject.transform.position;
        isDrag = true;
    }

    void OnMouseDrag()
    {
        if (!isDrag)
            return;

        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        gameObject.transform.position = mousePos;

        anim.SetBool("isMove", false);
        anim.SetBool("isAttack", false);
        anim.SetBool("isGetHit", false);

        unitManager.RemoveList(this);
    }

    void OnMouseUp()
    {
        if (!isDrag)
            return;

        gameObject.transform.position = ogPos;
        isDrag = false;

        unitManager.AddList(this);
    }

    IEnumerator ChargeAttack()
    {
        Vector3 chargePos = new(transform.position.x, transform.position.y, transform.position.z);
        GameObject charge = Instantiate(attackPrefabs[1], chargePos, Quaternion.identity, gameObject.transform);

        yield return new WaitForSeconds(1.0f);

        Vector3 attackPos = new Vector3(closeTarget.transform.position.x, transform.position.y, transform.position.z);
        GameObject attack = Instantiate(attackPrefabs[0], attackPos, Quaternion.identity, transform);
    }


    public void DecreaseSpawnCount()
    {
        if (unitGenerator != null)
            unitGenerator.SetCurrentSpawn(-1);
    }

    public void DecreaseHp(int value)
    {
        GetHit(value);
    }

    public void ForceKnockBack()
    {
        StartCoroutine(ForceKnockBackDelay());
    }

    public void ForceGetHit()
    {
        anim.SetBool("isGetHit", true);
    }

    public IEnumerator ForceKnockBackDelay()
    {
        if (!isForceKnocked)
        {
            rb.AddForce(Vector2.right * 8f, ForceMode2D.Impulse);
            isForceKnocked = true;
        }

        yield return new WaitForSeconds(2f);
        isForceKnocked = false;
    }

    public GameObject GetAttackPrefab(int index)
    {
        return attackPrefabs[index];
    }

    public GameObject GetCloseTarget()
    {
        return closeTarget;
    }

    public TeamType GetTeamType()
    {
        return teamType;
    }

    public AttackType GetAttackType()
    {
        return attackType;
    }

    public CardType GetCardType()
    {
        return cardType;
    }

    public int GetDamage()
    {
        return damage;
    }

    public bool GetIsDrag()
    {
        return isDrag;
    }

    public Color GetOgColor()
    {
        return ogColor;
    }

    public void SetColor(Color color)
    {
        spriteRend.color = color;
    }

    public void SetMoveSpeed(float percent)
    {
        if (!isStop)
        {
            moveSpeed -= moveSpeed * (1f - percent);
            Debug.Log(gameObject.name + ": " + moveSpeed);
        }
    }

    public void OgMoveSpeed()
    {
        moveSpeed = statSO.MoveSpeed;
    }
}
