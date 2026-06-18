using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CardAffect : MonoBehaviour
{
    [SerializeField] TeamType teamType;

    UnitManager unitManager;

    GameObject[] bothCastle;

    [SerializeField] Image goldIcon;
    [SerializeField] GameObject[] bgEffects;
    [SerializeField] SpriteRenderer background;
    [SerializeField] SpriteRenderer road;

    bool isEnviornmentCardActive;
    bool isRoadCardActive;
    bool isCastleCardActive;

    [SerializeField] Transform roadPanel;
    [SerializeField] Transform castleTransform;

    [SerializeField] Sprite[] goldIconSprite;
    [SerializeField] Sprite[] backgroundSprite;
    [SerializeField] Sprite[] roadSprite;

    [SerializeField] GameObject goldDropEffectPrefab;
    [SerializeField] GameObject walkwayPrefab;
    [SerializeField] GameObject firstholePrefab;  
    [SerializeField] GameObject drumManPrefab;
    [SerializeField] GameObject wavePrefab;

    void Start()
    {
        unitManager = UnitManager.instance;
        bothCastle = GameObject.FindGameObjectsWithTag("Castle");

        bgEffects[0].SetActive(false);
        bgEffects[1].SetActive(false);
    }

    public void SetEnvironment(int index, float time)
    {
        StartCoroutine(SetEnvironmentAffect(index, time));
    }

    private IEnumerator SetEnvironmentAffect(int index, float time)
    {
        background.sprite = backgroundSprite[index];
        road.sprite = roadSprite[index];

        yield return new WaitForSeconds(time);

        background.sprite = backgroundSprite[0];
        road.sprite = roadSprite[0];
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

        
        StartCoroutine(DesertAffect());
    }

    private IEnumerator DesertAffect()
    {
        SetEnvironment(1, 10f);

        for (float time = 0f; time < 10f; time += 2f)
        {
            SetActiveBg(0, 2f);

            foreach (Unit unit in unitManager.GetUnitLists())
            {
                if (unit == null)
                    continue;

                unit.SetMoveSpeed(0.7f);
            }

            yield return new WaitForSeconds(2f);
        }

        foreach (Unit unit in unitManager.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.OgMoveSpeed();
        }

        SetIsEnvironmentCardActive(false);
    }

    public void Volcano()
    {
        if (isEnviornmentCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsEnvironmentCardActive(true);
        StartCoroutine(VolcanoAffect());
    }

    IEnumerator VolcanoAffect()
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

        SetIsEnvironmentCardActive(false);
    }

    void DamageAll(int value)
    {
        foreach (Unit unit in unitManager.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.DecreaseHp(value);
        }

        foreach (GameObject castleObj in bothCastle)
        {
            if (castleObj == null)
                continue;

            Castle castle = castleObj.GetComponent<Castle>();
            castle.DecreaseHp(value);
        }
    }

    void SetColorAll(Color color)
    {
        foreach (Unit unit in unitManager.GetUnitLists())
        {
            if (unit == null)
                continue;

            unit.SetColor(color);
        }

        foreach (GameObject castleObj in bothCastle)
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

    public void SetIsEnvironmentCardActive(bool tf)
    {
       isEnviornmentCardActive = tf;
    }

    public void SetIsRoadCardActive(bool tf)
    {
        isEnviornmentCardActive = tf;
    }

    public void SetIsCastleCardActive(bool tf)
    {
        isEnviornmentCardActive = tf;
    }

    public void Walkway()
    {
        if (isRoadCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsRoadCardActive(true);
        GameObject walkway = Instantiate(walkwayPrefab, roadPanel);
    }

    public void Wormhole()
    {
        if (isRoadCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsRoadCardActive(true);
        GameObject firstHole = Instantiate(firstholePrefab, roadPanel);
    }

    public void Tax()
    {
        if (isCastleCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCastleCardActive(true);
        GameObject goldDropEffect = Instantiate(goldDropEffectPrefab, castleTransform);
        StartCoroutine(TaxAffect());
    }

    IEnumerator TaxAffect()
    {
        float goldIncreaseRate = GameManager.instance.GetGoldIncreaseRate();

        GameManager.instance.SetGold(25);
        GameManager.instance.SetGoldIncreaseRate(goldIncreaseRate);
        GameManager.instance.SetActiveDebuffText(true);
        goldIcon.sprite = goldIconSprite[1];
        SetIsCastleCardActive(false);

        yield return new WaitForSeconds(10f);
        GameManager.instance.SetGoldIncreaseRate(-goldIncreaseRate);
        GameManager.instance.SetActiveDebuffText(false);
        goldIcon.sprite = goldIconSprite[0];
    }
    public void Drum()
    {
        if (isCastleCardActive)
        {
            GameManager.instance.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCastleCardActive(true);
        StartCoroutine(DrumDelay());
    }

    IEnumerator DrumDelay()
    {
        GameObject drumMan = Instantiate(drumManPrefab, castleTransform);
        Animator anim = drumMan.GetComponent<Animator>();

        for (float t = 0; t < 0.8f; t += 0.1f)
        {
            drumMan.transform.Translate(0.12f, 0.12f, 0);
            yield return new WaitForSeconds(0.1f);
        }

        GameObject wave = Instantiate(wavePrefab, castleTransform);
        anim.SetBool("isReadyDrum", true);

        yield return new WaitForSeconds(5f);
        drumMan.GetComponent<SpriteRenderer>().flipX = true;

        for (float t = 0; t < 0.8f; t += 0.1f)
        {
            anim.SetBool("isReadyDrum", false);
            gameObject.transform.Translate(-0.1f, -0.1f, 0);
            yield return new WaitForSeconds(0.1f);
        }

        Destroy(drumMan);
        SetIsCastleCardActive(false);
    }
}
