using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum DropType
{
    None, Card, Unit
}

public class UnitCardDrop : MonoBehaviour
{
    [SerializeField] private DropType dropType;

    Card currentCard;
    Unit currentUnit;

    bool isOn;

    void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            if (currentCard != null)
            {
                CardManager.instance.CardCloseUp(currentCard.gameObject);
                isOn = true;
                currentCard = null;
                CardManager.instance.SetActiveCardDrop(false);
            }
            else if (currentUnit != null)
            {
                CardManager.instance.WasteUnit(currentUnit);
                currentUnit = null;
                CardManager.instance.ColorUnitDrop(Color.white);
            }
        }   
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.TryGetComponent<Card>(out Card card) && dropType == DropType.Card)
        {
            currentCard = card;
        }
        else if (coll.TryGetComponent<Unit>(out Unit unit) && dropType == DropType.Unit)
        {
            if (unit.teamCheck.TeamType == TeamType.Team)
                currentUnit = unit;
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (coll.TryGetComponent<Card>(out Card card) && dropType == DropType.Card)
        {
            currentCard = null;
            isOn = false;
        }
        else if(coll.TryGetComponent<Unit>(out Unit unit) && dropType == DropType.Unit)
        {
            currentUnit = null;
        }
    }

    public bool GetIsOn()
    {
        return isOn;
    }
}
