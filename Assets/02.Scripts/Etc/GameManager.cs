using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private GameObject taxDebuff;
    [SerializeField] private TextMeshProUGUI warnTxt;
    private Queue<TextMeshProUGUI> warnTxts;

    [SerializeField] private GameObject stageClearScreen;
    [SerializeField] private GameObject gameOverScreen;

    [SerializeField] private RectTransform rectWarnSlot;

    private int currentGold;
    private float goldIncreaseRate = 0.5f;
    private int goldAddAmount = 1;
    private float goldTimer = 0;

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
        warnTxts = new Queue<TextMeshProUGUI>();

        gameOverScreen.SetActive(false);
        stageClearScreen.SetActive(false);
        SetActiveDebuffText(false);

        currentGold = 10;
        goldText.text = currentGold.ToString() + "G";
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

    public float GetGoldIncreaseRate()
    {
        return goldIncreaseRate;
    }

    public void SetGold(int value)
    {
        currentGold += value;
        goldText.text = currentGold.ToString() + "G";
    }

    public void SetGoldIncreaseRate(float value)
    {
        goldIncreaseRate += value;
    }

    public void GameOver()
    {
        Debug.Log("게임오버");
        Time.timeScale = 0f;

        gameOverScreen.SetActive(true);
    }

    public void GameClear()
    {
        Debug.Log("클리어");
        Time.timeScale = 0f;

        stageClearScreen.SetActive(true);
    }

    public void SetActiveDebuffText(bool tf)
    {
        taxDebuff.SetActive(tf);
    }

    public void WarnTxtAdd(string text)
    {
        StartCoroutine(WarnTxtAddAffect(text));
    }

    private IEnumerator WarnTxtAddAffect(string text)
    {
        if (warnTxts.Count == 0)
        {
            warnTxt.text = text;
            warnTxts.Enqueue(Instantiate(warnTxt, rectWarnSlot));
        }
        else if (warnTxts.Count > 0)
        {
            warnTxt.text = text;
            warnTxts.Enqueue(Instantiate(warnTxt, new Vector3(rectWarnSlot.transform.position.x, rectWarnSlot.transform.position.y - (warnTxts.Count * 1f), rectWarnSlot.transform.position.z), Quaternion.identity, rectWarnSlot));
        }

        yield return new WaitForSeconds(2f);
        Destroy(warnTxts.Dequeue());
    }
}
