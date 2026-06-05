using UnityEngine;

public enum DropType
{
    None, Card, Unit
}

public class UnitCardDrop : MonoBehaviour
{
    [SerializeField] private CardManager cardManager;
    [SerializeField] private DropType dropType;
    [SerializeField] private int unitDropIndex;

    Card currentCard;
    Unit currentUnit;

    void Update()
    {
        if (cardManager.GetManageType() == ManageType.Team)
        {
            if (!Input.GetMouseButtonUp(0))
                return;

            if (dropType == DropType.Card)
            {
                if (currentCard == null)
                    return;

                cardManager.UseCard(currentCard.gameObject);
                cardManager.SetActiveCardDrop(false);

                currentCard = null;
            }
            else if (dropType == DropType.Unit)
            {
                if (currentUnit == null)
                    return;

                cardManager.WasteUnit(currentUnit, this);
                cardManager.ColorUnitDrop(this, Color.white);

                currentUnit = null;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.TryGetComponent<Card>(out Card card) && dropType == DropType.Card)
        {
            card.SetIsUsed(true);
            currentCard = card;
        }
        else if (coll.TryGetComponent<Unit>(out Unit unit) && dropType == DropType.Unit)
        {
            if (unit.GetTeamType() == TeamType.Team)
            {
                currentUnit = unit;
                cardManager.ColorUnitDrop(this, Color.green);
            }
            else if (unit.GetTeamType() == TeamType.Enemy)
            {
                cardManager.WasteUnit(currentUnit, this);
            }
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (coll.TryGetComponent<Card>(out Card card) && dropType == DropType.Card)
        {
            card.SetIsUsed(false);
            currentCard = null;
        }
        else if (coll.TryGetComponent<Unit>(out Unit unit) && dropType == DropType.Unit)
        {
            if (unit.GetTeamType() == TeamType.Team)
            {
                currentUnit = null;
                cardManager.ColorUnitDrop(this, Color.white);
            }
        }
    }

    public int GetUnitDropIndex()
    {
        return unitDropIndex;
    }
}
