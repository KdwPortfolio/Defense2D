using UnityEngine;

public enum SideType
{
    None, Team, Enemy
}

public class Arrow : MonoBehaviour
{
    [SerializeField] private SideType sideType;
    public GameObject arrowExplode;

    Rigidbody2D rb;

    private float arrowSpeed = 50f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(sideType == SideType.Team ? arrowSpeed: -arrowSpeed, 0f);
    }
    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.GetComponent<Arrow>() || (!coll.GetComponent<Unit>() && !coll.GetComponent<Castle>())) 
            return;

        TeamCheck target = coll.GetComponent<TeamCheck>();

        if (sideType == SideType.Team)
        {
            if (target.TeamType == TeamType.Enemy)
            {
                Vector3 currentPos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                Destroy(gameObject);

                GameObject explode = Instantiate(arrowExplode, currentPos, Quaternion.identity);
            }
        }
        else if (sideType == SideType.Enemy)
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
