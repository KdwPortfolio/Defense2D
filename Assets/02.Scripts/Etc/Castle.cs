using UnityEngine;

public class Castle : MonoBehaviour
{
    [SerializeField] TeamType teamType;
    [SerializeField] StatSO statSO;
    [SerializeField] Sprite[] castleDestroyLevel;

    SpriteRenderer spriteRend;
    Color ogColor;
    Animator anim;
    
    int health = 0;

    bool isDestroyed = false;

    void Awake()
    {
        spriteRend = GetComponent<SpriteRenderer>();
        ogColor = spriteRend.color;
        anim = GetComponent<Animator>();
    }

    void Start()
    {      
        health = statSO.Health;
        SetSprite(0);
    }

    public void DecreaseHp(int enemyDamage)
    {
        if (isDestroyed)
            return;

        health -= enemyDamage;
        Debug.Log("[" + gameObject.name + "] 남은 체력: " + health);

        if (health <= 0)
        {
            isDestroyed = true;

            anim.SetInteger("DestroyCount", 3);
            SetSprite(3);
        }
        else if (health < statSO.Health * 0.3f && health > 0)
        {
            anim.SetInteger("DestroyCount", 2);
            SetSprite(2);
        }
        else if (health <= statSO.Health * 0.6f && health > statSO.Health * 0.3f)
        {
            anim.SetInteger("DestroyCount", 1);
            SetSprite(1);
        }
    }

    public TeamType GetTeamType()
    {
        return teamType;
    }

    public Color GetOgColor()
    {
        return ogColor;
    }

    public void SetColor(Color color)
    {
        spriteRend.color = color;
    }

    public void SetSprite(int index)
    {
        spriteRend.sprite = castleDestroyLevel[index];
    }   
}
