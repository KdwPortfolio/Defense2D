using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CardAffect : MonoBehaviour
{
    UnitManager unitManager;
    GameManager gm;

    [SerializeField] GameObject[] bothCastle;

    [SerializeField] Image goldIcon;
    [SerializeField] GameObject[] bgEffects;
    [SerializeField] SpriteRenderer background;
    [SerializeField] SpriteRenderer road;

    bool isEnviornmentCardActive;
    bool isRoadCardActive;
    bool isCastleCardActive;

    [SerializeField] Transform roadPanel;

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
        gm = GameManager.instance;

        bgEffects[0].SetActive(false);
        bgEffects[1].SetActive(false);
    }

    public void SetEnvironment(int index, float time)
    {
        StartCoroutine(SetEnvironmentAffect(index, time));
    }

    IEnumerator SetEnvironmentAffect(int index, float time)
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

    IEnumerator SetActiveBgAffect(int index, float time)
    {
        bgEffects[index].SetActive(true);

        yield return new WaitForSeconds(time);

        bgEffects[index].SetActive(false);
    }

    public void Desert()
    {
        if (isEnviornmentCardActive)
        {
            gm.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        
        StartCoroutine(DesertAffect());
    }

    IEnumerator DesertAffect()
    {
        SetEnvironment(1, 10f);

        for(int i=0; i < 5; i++)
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
            gm.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsEnvironmentCardActive(true);
        StartCoroutine(VolcanoAffect());
    }

    IEnumerator VolcanoAffect()
    {
        SetEnvironment(2, 8f);

        for (int i=0; i < 4; i++)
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

    public void Walkway(TeamType cardTeam)
    {
        if (isRoadCardActive)
        {
            gm.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        GameObject walkway = Instantiate(walkwayPrefab, roadPanel);
        if (cardTeam == TeamType.Enemy)
            walkway.GetComponent<SpriteRenderer>().flipX = true;

        SetIsRoadCardActive(true);
    }

    public void Wormhole(TeamType cardTeam)
    {
        if (isRoadCardActive)
        {
            gm.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsRoadCardActive(true);
        Instantiate(firstholePrefab, roadPanel);
    }

    public void Tax(TeamType cardTeam)
    {
        if (isCastleCardActive)
        {
            gm.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCastleCardActive(true);

        Transform castleTransform = cardTeam == TeamType.Team ? bothCastle[0].transform : bothCastle[1].transform;
        GameObject goldDrop = Instantiate(goldDropEffectPrefab, castleTransform);
        goldDrop.transform.position = castleTransform.position;

        StartCoroutine(TaxAffect(cardTeam));
    }

    IEnumerator TaxAffect(TeamType cardTeam)
    {
        float goldIncreaseRate = gm.GetGoldIncreaseRate();

        gm.SetGold(25);
        gm.SetGoldIncreaseRate(goldIncreaseRate);

        if (cardTeam == TeamType.Team)
        {
            gm.SetActiveDebuffText(true);
            goldIcon.sprite = goldIconSprite[1];
        }

        SetIsCastleCardActive(false);

        yield return new WaitForSeconds(10f);
        gm.SetGoldIncreaseRate(-goldIncreaseRate);

        if (cardTeam == TeamType.Team)
        {
            gm.SetActiveDebuffText(false);
            goldIcon.sprite = goldIconSprite[0];
        }
    }

    public void Drum(TeamType cardTeam)
    {
        if (isCastleCardActive)
        {
            gm.WarnTxtAdd("아직 같은 타입의 카드가 발동 중입니다.");
            return;
        }

        SetIsCastleCardActive(true);
        StartCoroutine(DrumDelay(cardTeam));
    }

    IEnumerator DrumDelay(TeamType cardTeam)
    {
        GameObject drumMan = Instantiate(drumManPrefab);
        Animator anim = drumMan.GetComponent<Animator>();

        Transform castleTransform = cardTeam == TeamType.Team ? bothCastle[0].transform : bothCastle[1].transform;
        drumMan.transform.position = castleTransform.position;

       if (cardTeam == TeamType.Enemy)
            drumMan.GetComponent<SpriteRenderer>().flipX = true;

        float xMoveAmount = cardTeam == TeamType.Team ? 0.12f : -0.12f;

        for (float t = 0; t < 0.8f; t += 0.1f)
        {
            drumMan.transform.Translate(xMoveAmount, 0.12f, 0);
            yield return new WaitForSeconds(0.1f);
        }

        anim.SetBool("isReadyDrum", true);

        Instantiate(wavePrefab, castleTransform);
        if (cardTeam == TeamType.Enemy)
            wavePrefab.GetComponent<SpriteRenderer>().flipX = true;

        yield return new WaitForSeconds(3f);
        drumMan.GetComponent<SpriteRenderer>().flipX = cardTeam == TeamType.Team ? true : false;

        for (float t = 0; t < 0.6f; t += 0.1f)
        {
            anim.SetBool("isReadyDrum", false);
            gameObject.transform.Translate(-xMoveAmount, -0.12f, 0);
            yield return new WaitForSeconds(0.1f);
        }

        Destroy(drumMan);
        SetIsCastleCardActive(false);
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
   
}
