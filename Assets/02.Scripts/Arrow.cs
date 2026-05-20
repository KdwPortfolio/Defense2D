using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    public TeamCheck teamCheck;
    public GameObject arrowExplode;

    Rigidbody2D rb;

    private float arrowSpeed = 100f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(teamCheck.TeamType == TeamType.TeamAttack ? arrowSpeed: -arrowSpeed, 0f);
    }
    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.GetComponent<Arrow>() || !coll.GetComponent<Unit>()) 
            return;

        TeamCheck target = coll.GetComponent<TeamCheck>();

        if (teamCheck.TeamType == TeamType.TeamAttack)
        {
            if (target.TeamType == TeamType.Enemy)
            {
                Vector3 currentPos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                Destroy(gameObject);

                GameObject explode = Instantiate(arrowExplode, currentPos, Quaternion.identity);
            }
        }
        else if (teamCheck.TeamType == TeamType.EnemyAttack)
        {
            if (target.TeamType == TeamType.Team)
            {
                Vector3 currentPos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                Destroy(gameObject);

                GameObject explode = Instantiate(arrowExplode, currentPos, Quaternion.identity);
            }
        }
    }
}
