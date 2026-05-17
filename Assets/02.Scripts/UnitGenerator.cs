using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum SpawnType
{
    None, Team, Enemy
}

public class UnitGenerator : MonoBehaviour
{   
    public SpawnType spawnType;

    public SpawnSO[] spawnSO;
    public GameObject castle;

    Vector3 spawnPos;

    public Image[] buttonFills;
    public TextMeshProUGUI[] spawnPrices;
    public TextMeshProUGUI goldText;

    private int currentSpawn = 0;
    private int maxSpawn;

    private float[] cooltimes;

    void Start()
    {
        spawnPos = new Vector3(spawnType == SpawnType.Team ? castle.transform.position.x + 1.5f: castle.transform.position.x - 1.5f, -1.5f, 0f);
        cooltimes = new float[spawnSO.Length];
        maxSpawn = spawnType == SpawnType.Team ? 5 : 7;

        for (int i = 0; i < spawnSO.Length; i++)
        {
            if (spawnType == SpawnType.Team)
            {
                spawnPrices[i].text = spawnSO[i].Cost.ToString() + "G";
            }

            cooltimes[i] = spawnType == SpawnType.Team ? 0 : spawnSO[i].Cooltime;
        }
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

            if (spawnType == SpawnType.Team)
            {
                buttonFills[i].fillAmount = cooltimes[i] / spawnSO[i].Cooltime;
            }
            if (spawnType == SpawnType.Enemy && currentSpawn - 1 < maxSpawn)
            {
                if (cooltimes[i] <= 0)
                {
                    EnemySpawn(i);
                }
            }
        }
    }

    public void TeamSpawn(int index)
    {
        if (cooltimes[index] > 0 || GameManager.instance.GetGold() < spawnSO[index].Cost || currentSpawn - 1 >= maxSpawn)
            return;

        if (cooltimes[index] <= 0 && GameManager.instance.GetGold() >= spawnSO[index].Cost && currentSpawn - 1 < maxSpawn)
        {
            GameManager.instance.SetGold(-spawnSO[index].Cost);
            cooltimes[index] = spawnSO[index].Cooltime;

            Instantiate(spawnSO[index].Prefab, spawnPos, Quaternion.identity);
            currentSpawn++;
            Debug.Log(currentSpawn + " / " + maxSpawn);
        }
        else
        {
            if (GameManager.instance.GetGold() < spawnSO[index].Cost)
            {
                GameManager.instance.goldText.color = new(1f, 0, 0, 0.7f);
            }
            else if (cooltimes[index] > 0)
            {
                buttonFills[index].color = new(1f, 0, 0, 0.7f);
            }
        }
    }

    private void EnemySpawn(int index)
    {
        cooltimes[index] = spawnSO[index].Cooltime;

        Instantiate(spawnSO[index].Prefab, spawnPos, Quaternion.identity);
        currentSpawn++;
        Debug.Log(currentSpawn + " / " + maxSpawn);
    }

    public void DecreaseCurrentSpawn()
    {
        currentSpawn--;

        if (currentSpawn < 0)
        {
            currentSpawn = 0;
        }

        Debug.Log(currentSpawn + " / " + maxSpawn);
    }
}
