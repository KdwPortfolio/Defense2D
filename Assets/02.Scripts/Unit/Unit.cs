using UnityEngine;

public enum AttackType
{
    None, Single, Mage, Tank
}

public class Unit: MonoBehaviour
{
    [SerializeField] private AttackType atkType;
    public CardType cardType;

    public TeamCheck teamCheck;
    public StatSO statSO;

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

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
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
        {
            return;
        }

        anim.SetBool("isAttack", false);
        anim.SetBool("isMove", true);

        gameObject.transform.Translate(
            teamCheck.TeamType == TeamType.Team ?
            moveSpeed * Time.deltaTime : -moveSpeed * Time.deltaTime, 0, 0);
    }

    private void Attack()
    {
        if (range <= 0 || attackSpeed <= 0)
        {
            return;
        }

        if (atkType == AttackType.Single || atkType == AttackType.Tank)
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

    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (!coll.GetComponent<Hit>())
            return;

    }

    public void GetHit(int enemyDamage)
    {
        health -= enemyDamage;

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
                        teamCheck.TeamType == TeamType.Team ?
                        Vector2.left * Time.deltaTime * 300f : Vector2.right * Time.deltaTime * 300f, ForceMode2D.Impulse);

                anim.SetBool("isGetHit", true);
                knockBackCount--;
            }
        }
    }

    private void Die()
    {
        if (teamCheck.TeamType == TeamType.Team || teamCheck.TeamType == TeamType.Enemy)
        {
            moveSpeed = 0;
            gameObject.tag = "Untagged";

            anim.SetBool("isMove", false);
            anim.SetBool("isAttack", false);
            anim.SetBool("isDie", true);

            if (teamCheck.TeamType == TeamType.Enemy && goldDrop > 0)
            {
                GameManager.instance.SetGold(10);
            }
        }
    }

    private void DistanceEnemy()
    {
        TeamCheck[] targets = FindObjectsOfType<TeamCheck>();

        float closeDistance = float.MaxValue;
        closeTarget = null;

        foreach (TeamCheck target in targets)
        {
            if (target == null || target.gameObject == gameObject || target.TeamType == teamCheck.TeamType)
                continue;

            if (!target.TryGetComponent<Unit>(out Unit unit) && !target.TryGetComponent<Castle>(out Castle castle))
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
            moveSpeed = 0f;

            coolTimer += Time.deltaTime;

            if (coolTimer >= attackSpeed)
            {
                anim.SetBool("isMove", false);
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

    public int GetDamage()
    {
        return damage;
    }

    public void SetMoveSpeed(float percent)
    {
        moveSpeed -= (moveSpeed - moveSpeed * percent);
        Debug.Log(gameObject.name + ": " + moveSpeed);
    }

    public void OgMoveSpeed()
    {
        moveSpeed = statSO.MoveSpeed;
    }

    public void SetHealth(int value)
    {
        GetHit(value);
    }

    private void OnEnable()
    {
        UnitManager.instance.AddList(this);
    }

    private void OnDisable()
    {
        UnitManager.instance.RemoveList(this);
    }
}
