using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Walkway : MonoBehaviour
{
    [SerializeField] CardAffect cardAffect;

    private GameObject roadArea;
    private Animator anim;

    private float forceMoveAmount = 0.25f;

    private float stayTimer = 0;
    private float maxTime = 10f;

    private bool isPlaced;
    private bool isOnArea;

    void Start()
    {
        anim = GetComponent<Animator>();
        anim.SetBool("isUnitOn", false);

        roadArea = gameObject.transform.parent.gameObject;
        roadArea.GetComponent<BoxCollider2D>().enabled = true;
        roadArea.GetComponent<SpriteRenderer>().enabled = true;
    }

    void Update()
    {
        if (isPlaced)
            return;

        Vector3 camPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        camPos.y = roadArea.transform.position.y;
        camPos.z = 0;
        gameObject.transform.position = camPos;

        if (!Input.GetMouseButtonDown(0))
            return;

        if (!isOnArea)
            return;
        
        isPlaced = true;

        roadArea.GetComponent<BoxCollider2D>().enabled = false;
        roadArea.GetComponent<SpriteRenderer>().enabled = false;

        WaitDespawn();
    }

    public void WaitDespawn()
    {
        StartCoroutine(WaitDespawnDelay(maxTime));
    }

    private IEnumerator WaitDespawnDelay(float time)
    {
        yield return new WaitForSeconds(time);

        cardAffect.SetIsCardActive()
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.gameObject.CompareTag("RoadArea"))
        {
            isOnArea = true;
        }

        if (coll.gameObject.TryGetComponent<Unit>(out Unit unit) && isPlaced)
        {
            anim.SetBool("isUnitOn", true);

            if (unit.GetTeamType() == TeamType.Team)
            {
                unit.SetMoveSpeed(1.5f);
            }
            else if (unit.GetTeamType() == TeamType.Enemy)
            {
                unit.SetMoveSpeed(0.66f);
            }
        }
    }

    void OnTriggerStay2D(Collider2D coll)
    {
        if (coll.gameObject.TryGetComponent<Unit>(out Unit unit) && isPlaced)
        {
            unit.transform.Translate(forceMoveAmount * Time.deltaTime, 0, 0);
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (coll.gameObject.CompareTag("RoadArea"))
        {
            isOnArea = false;
        }

        if (coll.gameObject.TryGetComponent<Unit>(out Unit unit) && isPlaced)
        {
            unit.OgMoveSpeed();

            anim.SetBool("isUnitOn", false);
        }
    }
}
