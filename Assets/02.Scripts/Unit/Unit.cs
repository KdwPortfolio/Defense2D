
using UnityEngine;
using System.Collections;

public enum AttackType
{
    None, Single, Multiple, Mage 
}

public class Unit: MonoBehaviour
{
    private UnitManager teamUnitManager;

    [SerializeField] private AttackType atkType;
    public CardType cardType;

    public TeamCheck teamCheck;
    public StatSO statSO;

    SpriteRenderer spriteRend;
    Color ogColor;

    Vector2 mousePos;
    Vector2 ogPos;
    bool isDrag;

    UnitGenerator unitGenerator;

    Animator anim;
    Rigidbody2D rb;

    public GameObject[] attackPrefabs;
    GameObject closeTarget;

    private float coolTimer = float.MaxValue;

    private int health;
    private int damage;
    private float range;
    private float attackSpeed;
    private float moveSpeed;
    private int knockBackCount;
    private int maxKnockBack;
    private int goldDrop;

    private bool isStop;
    private bool isForceKnocked;
    private bool isDead;


    void Awake()
    {
        teamUnitManager = GameObject.FindGameObjectWithTag("UnitManager").GetComponent<UnitManager>();

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        health = statSO.Health;
        damage = statSO.Damage;
        range = statSO.Range;
        attackSpeed = statSO.AttackSpeed;
        moveSpeed = statSO.MoveSpeed;
        knockBackCount = maxKnockBack;
        maxKnockBack = statSO.KnockBackCount;
        goldDrop = statSO.GoldDrop;

        ogColor = spriteRend.color;
    }

    void Update()
    {
        DistanceEnemy();
    }

    public void SetGenerator(UnitGenerator ug)
    {
        unitGenerator = ug;
    }

    private void Move()
    {
        if (statSO.MoveSpeed <= 0)
            return;

        if (isDrag)
            return;

        anim.SetBool("isAttack", false);
        anim.SetBool("isGetHit", false);
        anim.SetBool("isMove", true);

        if (!isStop)
        {
            gameObject.transform.Translate(
            teamCheck.TeamType == TeamType.Team ?
            moveSpeed * Time.deltaTime : -moveSpeed * Time.deltaTime, 0, 0);
        }  
    }

    private void Attack()
    {
        if (range <= 0 || attackSpeed <= 0)
            return;

        if (isDrag)
            return;

        if (atkType == AttackType.Single || atkType == AttackType.Multiple)
        {
            Vector3 attackPos = new Vector3(teamCheck.TeamType == TeamType.Team ? transform.position.x + 0.5f : transform.position.x - 0.5f, transform.position.y + 0.5f, transform.position.z);
            GameObject attack = Instantiate(attackPrefabs[0], attackPos, Quaternion.identity, gameObject.transform);

            Hit hit = attack.GetComponent<Hit>();
            hit.SetDamage(teamCheck.TeamType, damage);
        }
        else if (atkType == AttackType.Mage)
        {
            Vector3 prePos = new(transform.position.x, transform.position.y, transform.position.z);
            GameObject preAttack = Instantiate(attackPrefabs[1], prePos, Quaternion.identity, gameObject.transform);

            preAttack.GetComponent<AnimHandle>().SetUnit(this);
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
                        teamCheck.TeamType == TeamType.Team ?
                        Vector2.left * Time.deltaTime * 500f : Vector2.right * Time.deltaTime * 500f, ForceMode2D.Impulse);

                anim.SetBool("isGetHit", true);
                knockBackCount--;
            }
        }
    }

    private void Die()
    {
        if (teamCheck.TeamType == TeamType.Team || teamCheck.TeamType == TeamType.Enemy)
        {
            if (isDead)
                return;

            gameObject.tag = "Untagged";
            isStop = true;

            anim.SetBool("isMove", false);
            anim.SetBool("isAttack", false);
            anim.SetBool("isGetHit", true);
            anim.SetBool("isDie", true);

            if (teamCheck.TeamType == TeamType.Enemy && goldDrop > 0)
            {
                GameManager.instance.SetGold(goldDrop);
            }

            isDead = true;
        }
    }

    private void DistanceEnemy()
    {
        if (isDrag)
            return;

        TeamCheck[] targets = FindObjectsOfType<TeamCheck>();

        float closeDistance = float.MaxValue;
        closeTarget = null;

        foreach (TeamCheck target in targets)
        {
            if (target == null || target.gameObject == gameObject || target.TeamType == teamCheck.TeamType)
                continue;

            Unit targetUnit = target.GetComponent<Unit>();
            Castle targetCastle = target.GetComponent<Castle>();

            if (targetUnit == null && targetCastle == null)
                continue;

            if (targetUnit != null && targetUnit.GetIsDrag())
                continue;

            float distance = Vector2.Distance(transform.position, target.transform.position);

            if (distance < closeDistance)
            {
                closeDistance = distance;
                closeTarget = target.gameObject;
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

    public void DecreaseSpawnCount()
    {
        if (unitGenerator != null)
            unitGenerator.SetCurrentSpawn(-1);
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
        return teamCheck.TeamType;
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

    public void SetHealth(int value)
    {
        GetHit(value);
        Debug.Log(gameObject.name + ": " + health);
    }

    public void SetColor(Color color)
    {
        spriteRend.color = color;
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
            rb.AddForce(Vector2.right * Time.deltaTime * 1000f, ForceMode2D.Impulse);
            isForceKnocked = true;
        }

        yield return new WaitForSeconds(2f);
        isForceKnocked = false;
    }

    void OnEnable()
    {
        if (GetTeamType() == TeamType.Team)
            teamUnitManager.AddList(this);
    }

    void OnDisable()
    {
        if (GetTeamType() == TeamType.Team)
            teamUnitManager.RemoveList(this);
    }

    void OnMouseDown()
    {
        if (teamCheck.TeamType != TeamType.Team)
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

        teamUnitManager.RemoveList(this);
    }

    void OnMouseUp()
    {
        if (!isDrag)
            return;

        gameObject.transform.position = ogPos;
        isDrag = false;

        teamUnitManager.AddList(this);
    }
}
