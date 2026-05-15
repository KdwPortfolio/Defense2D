using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public TextMeshProUGUI goldText;

    private int currentGold;
    private const float goldIncreaseRate = 0.5f;
    private int goldAddAmount = 1;
    private float goldTimer = 0;

    Color ogColor;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        goldText.text = currentGold.ToString() + "G";
        ogColor = goldText.color;
    }

    void Update()
    {
        GoldIncrease();
    }

    private void GoldIncrease()
    {
        goldTimer += Time.deltaTime;

        if (goldTimer >= goldIncreaseRate)
        {
            currentGold += goldAddAmount;
            goldText.text = currentGold.ToString() + "G";

            goldTimer = 0f;
        }
    }

    public int GetGold()
    {
        return currentGold;
    }

    public void SetGold(int value)
    {
        currentGold += value;
    }

    public void GameOver()
    {
        Debug.Log("게임오버");
    }

    public void GameClear()
    {
        Debug.Log("클리어");
    }

    public static IEnumerator Delay(float time)
    {
        yield return new WaitForSeconds(time);
    }
}
