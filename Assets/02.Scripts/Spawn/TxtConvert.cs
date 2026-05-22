
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class TxtConvert : MonoBehaviour
{
    public static TxtConvert instance;

    [SerializeField] private string fileName = "Stage1.txt";

    private Queue<SpawnData> spawnQueue = new Queue<SpawnData>();

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        LoadTxt();
    }

    private void LoadTxt()
    {
        string path = Application.dataPath + "/09.Stages/" + fileName;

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
    }

    public Queue<SpawnData> GetSpawnQueue()
    {
        return new Queue<SpawnData>(spawnQueue);
    }
}
