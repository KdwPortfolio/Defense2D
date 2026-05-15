using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UnitGenerator : MonoBehaviour
{
    public SpawnSO[] spawnSO;
    public GameObject teamCastle;
    public Image[] buttonFills;
    public TextMeshProUGUI[] spawnPrices;
    public TextMeshProUGUI goldText;

    Vector3 spawnPos;
    Color ogColor;

    private float[] cooltimes;

    void Start()
    {
        spawnPos = new Vector3(teamCastle.transform.position.x + 1.5f, -1.5f, 0f);
        cooltimes = new float[spawnSO.Length];

        for (int i = 0; i < spawnSO.Length; i++)
        {
            spawnPrices[i].text = spawnSO[i].Cost.ToString() + "G";
        }

        ogColor = buttonFills[0].color;
    }

    void Update()
    {
        Cooldown();
    }

    private void Cooldown()
    {
        for (int i = 0; i < spawnSO.Length; i++)
        {
            if (cooltimes[i] > 0)
            {
                cooltimes[i] -= Time.deltaTime;
            }

            buttonFills[i].fillAmount = cooltimes[i] / spawnSO[i].Cooltime;
        }
    }

    public void SpawnUnit(int index)
    {
        if (cooltimes[index] > 0 || GameManager.instance.GetGold() < spawnSO[index].Cost )
            return;

        if (cooltimes[index] <= 0 && GameManager.instance.GetGold() >= spawnSO[index].Cost)
        {
            GameManager.instance.SetGold(-spawnSO[index].Cost);
            cooltimes[index] = spawnSO[index].Cooltime;

            Instantiate(spawnSO[index].Prefab, spawnPos, Quaternion.identity);
        }
        else
        {
            if (GameManager.instance.GetGold() < spawnSO[index].Cost)
            {
                GameManager.instance.goldText.color = new(1f, 0, 0, 0.7f);
                GameManager.Delay(0.5f);
                GameManager.instance.goldText.color = ogColor;
            }
            else if (cooltimes[index] > 0)
            {
                buttonFills[index].color = new(1f, 0, 0, 0.7f);
                GameManager.Delay(0.5f);
                buttonFills[index].color = ogColor;
            }
        }
    }
}
