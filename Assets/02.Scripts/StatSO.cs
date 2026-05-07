using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Stat", menuName = "StatSO")]
public class StatSO : ScriptableObject
{
    public int damage;
    public int health;
    public float attackSpeed;
    public float moveSpeed;
}
