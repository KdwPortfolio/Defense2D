using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] TeamType teamType;
    [SerializeField] GameObject arrowExplode;

    Rigidbody2D rb;

    float arrowSpeed = 20f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(teamType == TeamType.Team ? arrowSpeed: -arrowSpeed, 0f);
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.GetComponent<Arrow>() || (!coll.GetComponent<Unit>() && !coll.GetComponent<Castle>())) 
            return;

        if (coll.TryGetComponent<Unit>(out Unit unit))
            if (unit.GetTeamType() == teamType)
                return;

        if (coll.TryGetComponent<Castle>(out Castle castle))
            if (castle.GetTeamType() == teamType)
                return;

        Vector3 currentPos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        Destroy(gameObject);

        GameObject explode = Instantiate(arrowExplode, currentPos, Quaternion.identity);
    }
}
