using UnityEngine;
using System.Collections;

public class AnimHandle : MonoBehaviour
{
    public void Despawn()
    {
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
