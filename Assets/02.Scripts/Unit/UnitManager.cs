using System.Collections.Generic;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
    public static UnitManager instance;

    List<Unit> unitLists = new List<Unit>();

    void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }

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
