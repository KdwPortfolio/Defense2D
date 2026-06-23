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
    UnitManager unitManager;
    EnemyAI enemyAI;

    [SerializeField] TeamType teamType;
    [SerializeField] AttackType attackType;
    [SerializeField] CardType cardType;
    [SerializeField] StatSO statSO;
    [SerializeField] GameObject[] attackPrefabs;

    Animator anim;
    Rigidbody2D rb;
    SpriteRenderer spriteRender;

    GameObject targetCastle; 
    GameObject closeTarget;   

    Color ogColor;

    Vector2 mousePos;
    Vector2 ogPos;    

    int health = 0;
    int damage = 0;    
    int knockBackCount = 0;
    int maxKnockBack = 0;
    int goldDrop = 0;
    float range = 0f;
    float attackSpeed = 0f;
    float moveSpeed = 0f;
    float coolTimer = float.MaxValue;

    bool isDrag = false;
    bool isStop = false;
    bool isForceKnocked = false;
    bool isDead = false;


    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRender = GetComponent<SpriteRenderer>();

        unitManager = UnitManager.instance;
    }

    void Start()
    {
        
        enemyAI = EnemyAI.instance;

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
        ogColor = spriteRender.color;
    }

    void Update()
    {
        DistanceEnemy();
    }

    void Move()
    {     
        if (isDrag)
            return;

        if (moveSpeed <= 0)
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
        Debug.Log("[" + gameObject.name + "] 남은 체력: " + health);

        if (health <= 0)
        {          
            Die();
            return;
        }

        if (maxKnockBack > 0)
        {
            if (health <= statSO.Health * ((float)knockBackCount / maxKnockBack + 1) && knockBackCount > 0)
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
            StopCoroutine(ChargeAttack());
        }

        if (teamType == TeamType.Enemy)
        {
            if (goldDrop > 0)
                GameManager.instance.SetGold(goldDrop);
        }

        isDead = true;
    }

    IEnumerator ChargeAttack()
    {
        Vector3 chargePos = new(transform.position.x, transform.position.y, transform.position.z);
        Instantiate(attackPrefabs[1], chargePos, Quaternion.identity, gameObject.transform);

        yield return new WaitForSeconds(1.0f);

        Vector3 attackPos = new Vector3(closeTarget.transform.position.x, closeTarget.transform.position.y, transform.position.z);
        Instantiate(attackPrefabs[0], attackPos, Quaternion.identity, gameObject.transform);
    }

    void DistanceEnemy()
    {
        if (isDrag)
            return;

        List<Unit> unitList = unitManager.GetUnitLists();
        
        float closeDistance = float.MaxValue;
        closeTarget = null;

        float distanceToCastle = Vector2.Distance(transform.position, targetCastle.transform.position);
        if (distanceToCastle < closeDistance)
        {
            closeDistance = distanceToCastle;
            closeTarget = targetCastle.gameObject;
        }

        foreach (Unit targetUnit in unitList)
        {
            if (targetUnit == null || targetUnit.GetTeamType() == GetTeamType())
                continue;
            
            if (targetUnit == null || targetUnit.GetIsDrag())
                continue;

            float distanceToEnemy = Vector2.Distance(transform.position, targetUnit.transform.position);         

            if (distanceToEnemy < closeDistance)
            {
                closeDistance = distanceToEnemy;
                closeTarget = targetUnit.gameObject;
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
        enemyAI.RemoveTypeList(this);
    }

    void OnMouseDown()
    {
        if (teamType != TeamType.Team)
            return;

        ogPos = gameObject.transform.position;
        isDrag = true;

        anim.SetBool("isMove", false);
        anim.SetBool("isAttack", false);
        anim.SetBool("isGetHit", false);

        unitManager.RemoveList(this);
    }

    void OnMouseDrag()
    {
        if (!isDrag)
            return;

        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        gameObject.transform.position = mousePos;          
    }

    void OnMouseUp()
    {
        if (!isDrag)
            return;

        gameObject.transform.position = ogPos;
        isDrag = false;

        unitManager.AddList(this);
    }


    public void DecreaseHp(int value)
    {
        GetHit(value);
    }

    public void ForceKnockBack()
    {
        if (isForceKnocked)
            return;

        StartCoroutine(ForceKnockBackDelay());
    }

    IEnumerator ForceKnockBackDelay()
    {
        rb.AddForce(teamType == TeamType.Team ? Vector2.right * 8f: Vector2.left * 8f, ForceMode2D.Impulse);
        anim.SetBool("isGetHit", true);
        isForceKnocked = true;

        yield return new WaitForSeconds(2f);
        anim.SetBool("isGetHit", false);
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
        spriteRender.color = color;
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
