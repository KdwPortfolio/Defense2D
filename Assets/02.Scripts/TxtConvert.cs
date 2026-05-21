using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class TxtConvert : MonoBehaviour
{
    public static TxtConvert instance;
    [SerializeField] private string fileName = "Stage01.txt";

    string memoTexts;
    string dataPath;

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
        LoadMemo();
    }

    private void LoadMemo()
    {
        dataPath = Path.Combine(Application.dataPath, "09.Stages", fileName);
        if (File.Exists(dataPath))
        {
            memoTexts = File.ReadAllText(dataPath);
            Debug.Log("ºÒ·¯¿È");

            Split();
        }
    }

    private void Split()
    {
        TextAsset textAsset = Resources.Load(memoTexts) as TextAsset;
        StringReader reader = new StringReader(textAsset.text);

        bool noMoreText = false;
        while(!noMoreText)
        {
            string line = reader.ReadLine();

            if (line == null)
            {
                noMoreText = true;
                break;
            }

            string[] data = line.Split(",");
        }
    }
}
