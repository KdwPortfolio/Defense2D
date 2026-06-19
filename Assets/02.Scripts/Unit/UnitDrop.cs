using UnityEngine;

public class UnitDrop : MonoBehaviour
{
    [SerializeField] TeamType teamType;

    [SerializeField] CardManager cardManager;
    Unit currentUnit;

    int unitDropIndex;

    void Update()
    {
        if (currentUnit == null)
            return;

        if (teamType == TeamType.Team)
        {
            if (!Input.GetMouseButtonUp(0))
                return;

            cardManager.WasteUnit(currentUnit, this);
            cardManager.ColorUnitDrop(this, Color.white);
        }
        else if (teamType == TeamType.Enemy)
        {
            //
        }
        
        currentUnit = null;
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.TryGetComponent<Unit>(out Unit unit))
        {
            if (unit.GetTeamType() == teamType)
            {
                currentUnit = unit;

                if (teamType == TeamType.Team)
                    cardManager.ColorUnitDrop(this, Color.green);
                else if (teamType == TeamType.Enemy)
                    cardManager.WasteUnit(unit, this);

            }
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (coll.TryGetComponent<Unit>(out Unit unit))
        {
            if (unit.GetTeamType() == teamType)
            {
                currentUnit = null;

                if (teamType == TeamType.Team)
                    cardManager.ColorUnitDrop(this, Color.white);
            }
        }
    }

    public int GetUnitDropIndex()
    {
        return unitDropIndex;
    }
}
