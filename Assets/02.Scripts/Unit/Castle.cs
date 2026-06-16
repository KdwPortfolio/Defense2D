using UnityEngine;

public class Castle : MonoBehaviour
{
    [SerializeField] TeamType teamType;
    StatSO statSO;

    SpriteRenderer spriteRend;
    Color ogColor;
    Animator anim;

    [SerializeField] Sprite[] castleDestroyLevel; 
    int health;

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
        health -= enemyDamage;

        if (health <= 0)
        {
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
