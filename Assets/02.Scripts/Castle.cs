using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Castle : MonoBehaviour
{
    public TeamCheck teamCheck;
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
        SetSprite(0);
    }

    public void GetHit(int enemyDamage)
    {
        health -= enemyDamage;
        Debug.Log("[" + gameObject.tag + "]" + "[" + gameObject.name + "] 남은 체력: " + health);

        if (health <= 0)
        {
            anim.SetInteger("DestroyCount", 3);
            SetSprite(3);

            if (teamCheck.TeamType == TeamType.Team)
                GameManager.instance.GameOver();
            else if (teamCheck.TeamType == TeamType.Enemy)
                GameManager.instance.GameClear(); 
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

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (teamCheck.TeamType != TeamType.Team && teamCheck.TeamType != TeamType.Enemy)
            return;

        TeamCheck theirType = coll.GetComponent<TeamCheck>();

        if (teamCheck.TeamType == TeamType.Team && theirType.TeamType == TeamType.Enemy)
        {
            int damage = int.Parse(coll.gameObject.name.Split('|')[2]);
            GetHit(damage);
        }
        else if (teamCheck.TeamType == TeamType.Enemy && theirType.TeamType == TeamType.Team)
        {
            int damage = int.Parse(coll.gameObject.name.Split('|')[2]);
            GetHit(damage);
        }
    }

    void SetSprite(int index)
    {
        spriteRenderer.sprite = castleLevel[index];
    }
}
