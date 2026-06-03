using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrumWave : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.gameObject.TryGetComponent<Unit>(out Unit unit))
        {
            if (unit.GetTeamType() == TeamType.Enemy)
            {
                unit.ForceKnockBack();
                unit.ForceGetHit();
            }
        }
    }
}
