using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UnitGenerator : MonoBehaviour
{
    public TeamCheck teamCheck;

    public SpawnSO[] spawnSO;
    public GameObject castle;

    Vector3 spawnPos;

    public Image[] buttonFills;
    public TextMeshProUGUI[] spawnPrices;
    public TextMeshProUGUI goldText;
    private float[] cooltimes;

    private int currentSpawn = 0;
    private int maxSpawn;

    void Start()
    {
        spawnPos = new Vector3(teamCheck.TeamType == TeamType.Team ? castle.transform.position.x + 1.5f: castle.transform.position.x - 1.5f, -1.5f, 0f);
        cooltimes = new float[spawnSO.Length];
        maxSpawn = teamCheck.TeamType == TeamType.Team ? 5 : 7;

        for (int i = 0; i < spawnSO.Length; i++)
        {
            if (teamCheck.TeamType == TeamType.Team)
            {
                spawnPrices[i].text = spawnSO[i].Cost.ToString() + "G";
            }

            cooltimes[i] = teamCheck.TeamType == TeamType.Team ? 0 : spawnSO[i].Cooltime;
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

            if (teamCheck.TeamType == TeamType.Team)
            {
                buttonFills[i].fillAmount = cooltimes[i] / spawnSO[i].Cooltime;
            }
            if (teamCheck.TeamType == TeamType.Enemy && currentSpawn - 1 < maxSpawn)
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
        if (cooltimes[index] > 0 || GameManager.instance.GetGold() < spawnSO[index].Cost || currentSpawn >= maxSpawn)
            return;

        GameManager.instance.SetGold(-spawnSO[index].Cost);
        cooltimes[index] = spawnSO[index].Cooltime;

        GameObject obj = Instantiate(spawnSO[index].Prefab, spawnPos, Quaternion.identity);
        obj.GetComponent<Unit>().SetGenerator(this);
        currentSpawn++;
    }

    private void EnemySpawn(int index)
    {
        cooltimes[index] = spawnSO[index].Cooltime;

        GameObject obj = Instantiate(spawnSO[index].Prefab, spawnPos, Quaternion.identity);
        obj.GetComponent<Unit>().SetGenerator(this);
        currentSpawn++;
    }

    public void SetCurrentSpawn()
    {
        currentSpawn--;
    }
}
