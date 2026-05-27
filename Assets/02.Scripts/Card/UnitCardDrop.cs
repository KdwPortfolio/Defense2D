using UnityEngine;

public enum DropType
{
    None, Card, Unit
}

public class UnitCardDrop : MonoBehaviour
{
    [SerializeField] private DropType dropType;
    [SerializeField] private int unitDropIndex;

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
            CardManager.instance.ColorUnitDrop(this, Color.white);

            currentUnit = null;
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
            if (unit.teamCheck.TeamType != TeamType.Team)
                return;

            currentUnit = unit;

            CardManager.instance.ColorUnitDrop(this, Color.green);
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
            currentUnit = null;
            CardManager.instance.ColorUnitDrop(this, Color.white);
        }
    }

    public int GetUnitDropIndex()
    {
        return unitDropIndex;
    }
}
