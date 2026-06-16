using UnityEngine;
using System.Collections;

public class AnimHandle : MonoBehaviour
{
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

    public void GameOver()
    {
        GameManager.instance.GameOver();
    }

    public void GameClear()
    {
        GameManager.instance.GameClear();
    }
}
