using System.Collections.Generic;
using UnityEngine;

public enum ManagerType
{
    None, Team, Enemy
}

public class UnitManager : MonoBehaviour
{
    [SerializeField] private ManagerType managerType;

    private List<Unit> unitLists = new List<Unit>();

    public void AddList(Unit unit)
    {
        if (unit == null)
            return;

        if (!unitLists.Contains(unit))
        {
            unitLists.Add(unit);
        }
    }

    public void RemoveList(Unit unit)
    {
        if (unit == null)
            return;

        if (unitLists.Contains(unit))
        {
            unitLists.Remove(unit);
        }
    }

    public List<Unit> GetUnitLists()
    {
        return unitLists;
    }
}
