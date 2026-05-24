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

    void Update()
    {
        if (!Input.GetMouseButtonUp(0))
            return;

        if (dropType == DropType.Card)
        {
            if (currentCard == null)
                return;

            CardManager.instance.UseCard(currentCard.gameObject);
            CardManager.instance.SetActiveCardDrop(false);
            currentCard = null;
        }
        else if (dropType == DropType.Unit)
        {
            if (currentUnit == null)
                return;

            CardManager.instance.WasteUnit(currentUnit, this);
            CardManager.instance.ColorUnitDrop(Color.white);
            currentUnit = null;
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
            if (unit.teamCheck.TeamType != TeamType.Team)
                return;

            currentUnit = unit;
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (coll.TryGetComponent<Card>(out Card card) && dropType == DropType.Card)
        {
            currentCard = null;
        }
        else if(coll.TryGetComponent<Unit>(out Unit unit) && dropType == DropType.Unit)
        {
            currentUnit = null;
        }
    }

    public DropType GetDropType()
    {
        return dropType;
    }

    public UnitCardDrop GetUnitCardDrop()
    {
        return this;
    }
}
