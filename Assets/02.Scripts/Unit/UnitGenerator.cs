using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TeamGenerator : MonoBehaviour
{
    public static TeamGenerator instance;
    UnitManager unitManager;

    [SerializeField] SpawnSO[] spawnSO;
    [SerializeField] Transform castle;
    [SerializeField] Image[] buttonFill;
    [SerializeField] TextMeshProUGUI[] spawnPrice;

    Vector3 spawnPos;

    float[] cooltimes;
    int currentSpawn = 0;
    int maxSpawn = 15;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        unitManager = UnitManager.instance;

        spawnPos = new Vector3(castle.position.x + 0.5f, -1.5f, 0f);
        cooltimes = new float[spawnSO.Length];

        for (int i = 0; i < spawnSO.Length; i++)
        {
            spawnPrice[i].text = spawnSO[i].Cost.ToString() + "G";
            cooltimes[i] = 0;
        }
    }

    void Update()
    {
        Cooldown();
    }

    void Cooldown()
    {
        for (int i = 0; i < spawnSO.Length; i++)
        {
            if (cooltimes[i] > 0)
            {
                cooltimes[i] -= Time.deltaTime;
            }

            buttonFill[i].fillAmount = cooltimes[i] / spawnSO[i].Cooltime;
        }
    }

    public void TeamSpawn(int index)
    {
        if (cooltimes[index] > 0)
        {
            GameManager.instance.WarnTxtAdd("소환 쿨타임입니다.");
            return;
        }

        if (GameManager.instance.GetGold() < spawnSO[index].Cost)
        {
            GameManager.instance.WarnTxtAdd("골드가 부족합니다.");
            return;
        }
        
        if (currentSpawn >= maxSpawn)
        {
            GameManager.instance.WarnTxtAdd("최대 유닛 수에 도달했습니다. [" + maxSpawn + "명]");
            return;
        }

        GameManager.instance.SetGold(-spawnSO[index].Cost);
        cooltimes[index] = spawnSO[index].Cooltime;

        GameObject unit = Instantiate(spawnSO[index].Prefab, spawnPos, Quaternion.identity);
        currentSpawn++;
    }

    public void SetCurrentSpawn(int value)
    {
        currentSpawn += value;
    }

    public void SetMaxSpawn(int value)
    {
        maxSpawn += value;
    }
}
