using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TeamType
{
    None, Team, Enemy, TeamAttack, EnemyAttack
}

public class TeamCheck : MonoBehaviour
{
    [SerializeField] private TeamType teamType;
    public TeamType TeamType { get { return teamType; } }
}
