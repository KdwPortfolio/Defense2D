using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Side
{
    None, Team, Enemy
}

public class Arrow : MonoBehaviour
{
    public Side side;
    public GameObject arrowExplode;

    private float arrowSpeed = 0.05f;

    void Update()
    {
        transform.Translate(side == Side.Team ? arrowSpeed : -arrowSpeed, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.TryGetComponent<Arrow>(out _) || !coll.TryGetComponent<Unit>(out _))
            return;

        Unit theirUnit = coll.GetComponent<Unit>();

        if (side == Side.Team)
        {
            if (theirUnit.objectType == ObjectType.Enemy || theirUnit.objectType == ObjectType.EnemyCastle)
            {
                Vector3 currentPos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                Destroy(gameObject);
                GameObject explode = Instantiate(arrowExplode, currentPos, Quaternion.identity);
            }
        }
        else if (side == Side.Enemy)
        {
            if (theirUnit.objectType == ObjectType.Team || theirUnit.objectType == ObjectType.TeamCastle)
            {
                Vector3 currentPos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                Destroy(gameObject);
                GameObject explode = Instantiate(arrowExplode, currentPos, Quaternion.identity);
            }
        }
    }
}
