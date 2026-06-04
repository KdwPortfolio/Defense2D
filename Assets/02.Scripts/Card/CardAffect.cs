using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardAffect : MonoBehaviour
{
    public static CardAffect instance;
    Animator anim;

    private bool isEnviornmentCardActive;
    private bool isRoadCardActive;
    private bool isCastleCardActive;

    [SerializeField] private Transform enviornmentPanel;
    [SerializeField] private Transform roadPanel;
    [SerializeField] private Transform castlePanel;

    [SerializeField] private SpriteRenderer background;
    [SerializeField] private SpriteRenderer road;
    [SerializeField] private Sprite[] backgrounds;
    [SerializeField] private Sprite[] roads;

    [SerializeField] private GameObject[] bgEffects;
    [SerializeField] private GameObject[] castles;

    [SerializeField] private GameObject walkway;
    [SerializeField] private GameObject firstWormhole;
    [SerializeField] private GameObject goldDropEffect;
    [SerializeField] private Image goldIcon;
    [SerializeField] private Sprite[] goldIconPrefabs;
    [SerializeField] private GameObject drumMan;
    [SerializeField] private GameObject wavePrefab;

    void Start()
    {
        bgEffects[0].SetActive(false);
        bgEffects[1].SetActive(false);
    }

    public void SetEnvironment(int index, float time)
    {
        StartCoroutine(SetEnvironmentAffect(index, time));
    }

    private IEnumerator SetEnvironmentAffect(int index, float time)
    {
        background.sprite = backgrounds[index];
        road.sprite = roads[index];

        yield return new WaitForSeconds(time);

        background.sprite = backgrounds[0];
        road.sprite = roads[0];
    }

    public void SetActiveBg(int index, float time)
    {
        StartCoroutine(SetActiveBgAffect(index, time));
    }

    private IEnumerator SetActiveBgAffect(int index, float time)
    {
        bgEffects[index].SetActive(true);

        yield return new WaitForSeconds(time);

        bgEffects[index].SetActive(false);
    }

    public void Desert()
    {
        if (isEnviornmentCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCardActive(isEnviornmentCardActive, true);
        StartCoroutine(DesertAffect());
        SetIsCardActive(isEnviornmentCardActive, false);
    }

    private IEnumerator DesertAffect()
    {
        SetEnvironment(1, 10f);

        for (float time = 0f; time < 10f; time += 2f)
        {
            SetActiveBg(0, 2f);

            foreach (Unit unit in UnitManager.instance.GetUnitLists())
            {
                if (unit == null)
                    continue;

                unit.SetMoveSpeed(0.7f);
            }

            yield return new WaitForSeconds(2f);
        }

        foreach (Unit unit in UnitManager.instance.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.OgMoveSpeed();
        }
    }

    public void Volcano()
    {
        if (isEnviornmentCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCardActive(isEnviornmentCardActive, true);
        StartCoroutine(VolcanoAffect());
        SetIsCardActive(isEnviornmentCardActive, false);
    }

    private IEnumerator VolcanoAffect()
    {
        SetEnvironment(2, 8f);

        for (float time = 0f; time < 8f; time += 2f)
        {
            bgEffects[1].SetActive(true);
            DamageAll(10);
            SetColorAll(Color.red);

            yield return new WaitForSeconds(0.5f);

            bgEffects[1].SetActive(false);
            SetColorAll(Color.white);

            yield return new WaitForSeconds(1.5f);
        }
    }

    private void DamageAll(int value)
    {
        foreach (Unit unit in UnitManager.instance.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.SetHealth(value);
        }

        foreach (GameObject castleObj in castles)
        {
            if (castleObj == null)
                continue;

            Castle castle = castleObj.GetComponent<Castle>();
            castle.GetHit(value);
        }
    }

    private void SetColorAll(Color color)
    {
        foreach (Unit unit in UnitManager.instance.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.SetColor(color);
        }

        foreach (GameObject castleObj in castles)
        {
            if (castleObj == null)
                continue;

            Castle castle = castleObj.GetComponent<Castle>();
            castle.SetColor(color);
        }
    }

    public bool GetIsEnviornmentCardActive()
    {
        return isEnviornmentCardActive;
    }

    public bool GetIsRoadCardActive()
    {
        return isRoadCardActive;
    }

    public bool GetIsCastleCardActive()
    {
        return isCastleCardActive;
    }

    public void SetIsCardActive(bool type, bool tf)
    {
        type = tf;
    }

    public void Walkway()
    {
        if (isRoadCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCardActive(isRoadCardActive, true);
        StartCoroutine(WalkwayStay());
    }

    private IEnumerator WalkwayStay()
    {
        GameObject walkwayObj = Instantiate(walkway, roadPanel);
        yield return new WaitForSeconds(10f);

        SetIsCardActive(isRoadCardActive, false);
        Destroy(walkwayObj);
    }

    public void Wormhole()
    {
        if (isRoadCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCardActive(isRoadCardActive, true);
        GameObject firstHole = Instantiate(firstWormhole, roadPanel);
    }

    public void Tax()
    {
        if (isCastleCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCardActive(isCastleCardActive, true);
        GameObject obj = Instantiate(goldDropEffect, castles[0].transform);
        StartCoroutine(TaxAffect());
    }

    private IEnumerator TaxAffect()
    {
        float goldIncreaseRate = GameManager.instance.GetGoldIncreaseRate();

        GameManager.instance.SetGold(25);
        GameManager.instance.SetGoldIncreaseRate(goldIncreaseRate);
        GameManager.instance.SetActiveDebuffText(true);
        goldIcon.sprite = goldIconPrefabs[1];

        yield return new WaitForSeconds(5f);
        SetIsCardActive(isCastleCardActive, false);

        yield return new WaitForSeconds(10f);
        GameManager.instance.SetGoldIncreaseRate(-goldIncreaseRate);
        GameManager.instance.SetActiveDebuffText(false);
        goldIcon.sprite = goldIconPrefabs[0];
    }
    public void Drum()
    {
        if (isCastleCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCardActive(isCastleCardActive, true);
        StartCoroutine(DrumDelay());
    }

    private IEnumerator DrumDelay()
    {
        GameObject obj = Instantiate(drumMan, castles[0].transform);
        anim = obj.GetComponent<Animator>();

        for (float t = 0; t < 0.8f; t += 0.1f)
        {
            obj.transform.Translate(0.12f, 0.12f, 0);
            yield return new WaitForSeconds(0.1f);
        }

        GameObject obj2 = Instantiate(wavePrefab, castles[0].transform);
        anim.SetBool("isReadyDrum", true);

        yield return new WaitForSeconds(5f);
        SetIsCardActive(isCastleCardActive, false);
    }
}
