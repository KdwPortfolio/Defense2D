using UnityEngine;
using System.Collections;

public class AnimHandle : MonoBehaviour
{
    Unit unit;
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void Despawn()
    {
        Destroy(gameObject);
    }

    public IEnumerator DrumManDespawn()
    {
        gameObject.GetComponent<SpriteRenderer>().flipX = true;

        for (float t = 0; t < 0.8f; t += 0.1f)
        {
            anim.SetBool("isReadyDrum", false);
            gameObject.transform.Translate(-0.1f, -0.1f, 0);
            yield return new WaitForSeconds(0.1f);
        }

        Destroy(gameObject);
    }

    public void UnitStopGetHit()
    {
        anim.SetBool("isGetHit", false);
    }

    public void SetUnit(Unit u)
    {
        unit = u;
    }

    public void MageAttack()
    {
        GameObject closeTarget = unit.GetCloseTarget();
        GameObject mageAttackPrefab = unit.GetAttackPrefab(0);

        Vector3 attackPos = new Vector3(closeTarget.transform.position.x, closeTarget.transform.position.y + 2.5f, closeTarget.transform.position.z);
        GameObject mageAttack = Instantiate(mageAttackPrefab, attackPos, Quaternion.identity, unit.transform);

        Hit hit = mageAttack.GetComponent<Hit>();
        hit.SetDamage(unit.teamCheck.TeamType, unit.GetDamage());
    }

    public void GameOver()
    {
        GameManager.instance.GameOver();
    }

    public void GameClear()
    {
        GameManager.instance.GameClear();
    }

    public void SetActiveOut()
    {

    }
}
