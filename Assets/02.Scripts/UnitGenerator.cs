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

    private float[] cooltimes;
    private float goldTimer = 0;
    private float goldIncreaseRate = 1f;

    private int currentGold = 0;
    private int goldAddAmount = 3;

    void Start()
    {
        spawnPos = new Vector3(teamCastle.transform.position.x + 1.5f, -1.5f, 0f);
        cooltimes = new float[spawnSO.Length];
        goldText.text = currentGold.ToString() + "G";

        for (int i = 0; i < spawnSO.Length; i++)
        {
            spawnPrices[i].text = spawnSO[i].Cost.ToString() + "G";
        }
    }

    void Update()
    {
        GoldIncrease();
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

    public void SpawnUnit(int index)
    {
        if (cooltimes[index] > 0 || currentGold < spawnSO[index].Cost )
            return;

        if (cooltimes[index] <= 0 && currentGold >= spawnSO[index].Cost)
        {
            currentGold -= spawnSO[index].Cost;
            goldText.text = currentGold.ToString() + "G" ;

            cooltimes[index] = spawnSO[index].Cooltime;
            Button.

            Instantiate(spawnSO[index].Prefab, spawnPos, Quaternion.identity);
        }
    }
}
