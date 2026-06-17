using UnityEngine;

public class UnitDrop : MonoBehaviour
{
    [SerializeField] TeamType teamType;

    CardManager cardManager;
    Unit currentUnit;

    int unitDropIndex;

    void Start()
    {
        cardManager = CardManager.instance;
    }

    void Update()
    {
        if (!Input.GetMouseButtonUp(0))
            return;

        if (currentUnit == null)
            return;

        if (teamType == TeamType.Team)
        {
            cardManager.WasteTeamUnit(currentUnit, this);
            cardManager.ColorUnitDrop(this, Color.white);
        }
        else if (teamType == TeamType.Enemy)
        {
            //
        }
        
        currentUnit = null;

        //if (dropType == DropType.Card)
        //{
        //    if (currentCard == null)
        //        return;

        //    cardManager.UseTeamCard(currentCard.gameObject);
        //    cardManager.SetActiveCardDrop(false);

        //    currentCard = null;
        //}
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        //if (coll.TryGetComponent<Card>(out Card card) && dropType == DropType.Card)
        //{
        //    card.SetIsUsed(true);
        //    currentCard = card;
        //}

        if (coll.TryGetComponent<Unit>(out Unit unit))
        {
            if (unit.GetTeamType() == teamType)
            {
                currentUnit = unit;
                cardManager.ColorUnitDrop(this, Color.green);
            }
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        //if (coll.TryGetComponent<Card>(out Card card) && dropType == DropType.Card)
        //{
        //    card.SetIsUsed(false);
        //    currentCard = null;
        //}

        if (coll.TryGetComponent<Unit>(out Unit unit))
        {
            if (unit.GetTeamType() == teamType)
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
