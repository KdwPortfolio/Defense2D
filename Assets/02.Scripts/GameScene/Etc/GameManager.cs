using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] Button pauseButton;
    [SerializeField] Button backButton;
    [SerializeField] GameObject PauseObj;

    [SerializeField] TextMeshProUGUI goldText;
    [SerializeField] GameObject taxDebuff;
    [SerializeField] TextMeshProUGUI warnTxt;

    [SerializeField] GameObject stageClearScreen;
    [SerializeField] GameObject gameOverScreen;

    [SerializeField] RectTransform rectWarnSlot;

    Queue<TextMeshProUGUI> warnTxts = new Queue<TextMeshProUGUI>();

    int currentGold;
    float goldIncreaseRate = 0.5f;
    int goldAddAmount = 1;
    float goldTimer = 0;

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

        PauseObj.SetActive(false);
    }

    void Start()
    {
        pauseButton.onClick.AddListener(PauseGame);
        backButton.onClick.AddListener(BackGame);

        gameOverScreen.SetActive(false);
        stageClearScreen.SetActive(false);
        SetActiveDebuffText(false);

        currentGold = 10;
        goldText.text = $"{currentGold}G";
    }

    void Update()
    {
        GoldIncrease();
    }

    void PauseGame()
    {
        PauseObj.SetActive(true);
        Time.timeScale = 0f;
    }

    void BackGame()
    {
        PauseObj.SetActive(false);
        Time.timeScale = 1f;
    }

    void GoldIncrease()
    {
        goldTimer += Time.deltaTime;

        if (goldTimer >= goldIncreaseRate)
        {
            currentGold += goldAddAmount;
            goldText.text = $"{currentGold}G";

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
        goldText.text = $"{currentGold}G";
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

    IEnumerator WarnTxtAddAffect(string text)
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
