using UnityEngine;

public class Castle : MonoBehaviour
{
    public TeamCheck teamCheck;
    public StatSO statSO;

    SpriteRenderer spriteRend;
    Color ogColor;

    public Sprite[] castleLevel;
    Animator anim;

    private int health;

    void Start()
    {
        spriteRend = GetComponent<SpriteRenderer>();
        ogColor = spriteRend.color;
        anim = GetComponent<Animator>();

        health = statSO.Health;
        SetSprite(0);
    }

    public void GetHit(int enemyDamage)
    {
        health -= enemyDamage;
        Debug.Log("[" + gameObject.name + "] 남은 체력: " + health);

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

    public Color GetOgColor()
    {
        return ogColor;
    }

    void SetSprite(int index)
    {
        spriteRend.sprite = castleLevel[index];
    }

    public void SetColor(Color color)
    {
        spriteRend.color = color;
    }
}
