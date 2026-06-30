using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] GameObject startObj;
    [SerializeField] GameObject lobbyObj;
    [SerializeField] GameObject stageObj;

    [SerializeField] Button startButton;

    [SerializeField] Button playButton;
    [SerializeField] Button unitButton;
    [SerializeField] Button achievementButton;
    [SerializeField] Button settingButton;

    [SerializeField] Button forestStageButton;
    [SerializeField] Button nextStageButton;

    void Awake()
    {
        startObj.SetActive(true);
        lobbyObj.SetActive(false);
        stageObj.SetActive(false);
    }

    void Start()
    {
        startButton.onClick.AddListener(GoToLobby);

        playButton.onClick.AddListener(SelectStage);
        unitButton.onClick.AddListener(GoToUnit);
        achievementButton.onClick.AddListener(GoToAchievement);
        settingButton.onClick.AddListener(GoToSetting);

        forestStageButton.onClick.AddListener(PlayForestStage);
    }

    void GoToLobby()
    {
        Debug.Log("로비로 이동");
        startObj.SetActive(false);
        lobbyObj.SetActive(true);
    }

    void SelectStage()
    {
        Debug.Log("맵 선택으로 이동");
        lobbyObj.SetActive(false);
        stageObj.SetActive(true);
    }

    void PlayForestStage()
    {
        Debug.Log("숲 스테이지 플레이");
        SceneManager.LoadScene("ForestStageScene");
    }

    void GoToUnit()
    {
        Debug.Log("유닛으로 이동");
        lobbyObj.SetActive(false);
    }

    void GoToAchievement()
    {
        Debug.Log("업적으로 이동");
        lobbyObj.SetActive(false);
    }

    void GoToSetting()
    {
        Debug.Log("설정으로 이동");
        lobbyObj.SetActive(false);
    }
}
