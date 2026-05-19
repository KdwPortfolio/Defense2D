using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CastleType
{
    None, Team, Enemy
}

public class Castle : MonoBehaviour
{
    public CastleType castleType;
    public StatSO statSO;

    SpriteRenderer spriteRenderer;
    public Sprite[] castleLevel;

    Animator anim;

    private int health;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        health = statSO.Health;
    }

    public void GetHit(int enemyDamage)
    {
        health -= enemyDamage;
        Debug.Log("[" + gameObject.tag + "]" + "[" + gameObject.name + "] 남은 체력: " + health);

        if (health <= 0)
        {
            if (castleType == CastleType.Team)
                GameManager.instance.GameOver();
            else if (castleType == CastleType.Enemy)
                GameManager.instance.GameClear(); 
        }
        else if (health < 0.3f && health > 0)
        {
            spriteRenderer.sprite = castleLevel[2];
        }
        else if (health <= statSO.Health * 0.6f && health > 0.3f)
        {
            spriteRenderer.sprite = castleLevel[1];
        }
    }
}
