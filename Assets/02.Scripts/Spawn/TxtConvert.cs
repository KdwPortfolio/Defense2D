using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class TxtConvert : MonoBehaviour
{
    public static TxtConvert instance;

    [SerializeField] private EnemyGenerator enemyGenerator;

    private string[] fileName = new string[4];

    private Queue<SpawnData> spawnQueue = new Queue<SpawnData>();

    private int waveCount = 0;

    private int minRand = 0;
    private int maxRand = 0;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        for (int i = 1; i < fileName.Length; i++)
        {
            fileName[i] = "Wave" + i + ".txt";
        }

        WaveUpgrade();
    }

    public void WaveUpgrade()
    {
        waveCount++;
        StartCoroutine(WaveUpgradeDelay(waveCount));
    }

    private IEnumerator WaveUpgradeDelay(int wave)
    {
        float delay = 999f;

        if (wave >= 5)
        {
            delay = 30f;
            minRand = 2;
            maxRand = 4;
        }
        else if (wave == 4)
        {
            delay = 20f;
            minRand = 3;
            maxRand = 4;
        }
        else if (wave == 3)
        {
            delay = 20f;
            minRand = 2;
            maxRand = 3;
        }
        else if (wave == 2)
        {
            delay = 15f;
            minRand = 1;
            maxRand = 2;
        }
        if (wave == 1)
        {
            delay = 5f;
            minRand = 1;
            maxRand = 1;
        }

        yield return new WaitForSeconds(delay);
        LoadTxt();
        WaveUpgrade();
    }

    private void LoadTxt()
    {
        int rand = Random.Range(minRand, maxRand + 1);

        string path = Application.dataPath + "/09.Stages/" + fileName[rand];
        Debug.Log(rand);

        if (!File.Exists(path))
        {
            Debug.LogError("파일을 찾을 수 없음: " + path);
            return;
        }

        string text = File.ReadAllText(path);

        SplitText(text);
    }

    private void SplitText(string text)
    {
        spawnQueue.Clear();

        StringReader reader = new StringReader(text);

        while (true)
        {
            string line = reader.ReadLine();

            if (line == null)
                break;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] data = line.Split(',');

            if (data.Length < 2)
            {
                Debug.LogWarning("형식 안 맞음: " + line);
                continue;
            }

            string unitName = data[0].Trim();
            string delayText = data[1].Trim();

            if (!float.TryParse(delayText, NumberStyles.Float, CultureInfo.InvariantCulture, out float delay))
            {
                Debug.LogWarning("딜레이 값 오류:  " + line);
                continue;
            }

            SpawnData spawnData = new SpawnData(unitName, delay);
            spawnQueue.Enqueue(spawnData);
        }

        Debug.Log(spawnQueue.Count + "개 로드 완료");

        enemyGenerator.StartSpawn(GetSpawnQueue());
    }

    public Queue<SpawnData> GetSpawnQueue()
    {
        return new Queue<SpawnData>(spawnQueue);
    }
}
