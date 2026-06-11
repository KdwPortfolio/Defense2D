using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UnitGenerator : MonoBehaviour
{
    [SerializeField] UnitManager teamUnitManager;

    public SpawnSO[] spawnSO;
    public GameObject castle;

    Vector3 spawnPos;

    public Image[] buttonFills;
    public TextMeshProUGUI[] spawnPrices;
    public TextMeshProUGUI goldText;
    private float[] cooltimes;

    private int currentSpawn = 0;
    private int maxSpawn = 15;

    void Start()
    {
        spawnPos = new Vector3(castle.transform.position.x + 0.5f, -1.5f, 0f);
        cooltimes = new float[spawnSO.Length];

        for (int i = 0; i < spawnSO.Length; i++)
        {
            spawnPrices[i].text = spawnSO[i].Cost.ToString() + "G";
            cooltimes[i] = 0;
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

            buttonFills[i].fillAmount = cooltimes[i] / spawnSO[i].Cooltime;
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
            GameManager.instance.WarnTxtAdd("최대 유닛 수에 도달했습니다. [" + maxSpawn + "마리]");
            return;
        }

        GameManager.instance.SetGold(-spawnSO[index].Cost);
        cooltimes[index] = spawnSO[index].Cooltime;

        GameObject obj = Instantiate(spawnSO[index].Prefab, spawnPos, Quaternion.identity);
        Unit unit = obj.GetComponent<Unit>();
        teamUnitManager.AddList(unit);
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
