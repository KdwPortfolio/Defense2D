using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UnitGenerator : MonoBehaviour
{
    public GameObject warriorPrefab;
    public GameObject archorPrefab;
    public GameObject magePrefab;
    public GameObject tankPrefab;
    public GameObject assasinPrefab;

    Vector3 spawnPos;
    
    void Start()
    {
        spawnPos = new Vector3(transform.position.x, transform.position.y, transform.position.z);
    }
    public void WarriorButtonClicked()
    {
        GameObject warrior = Instantiate(warriorPrefab, spawnPos, Quaternion.identity);
    }

    public void ArchorButtonClicked()
    {
        GameObject archor = Instantiate(archorPrefab, spawnPos, Quaternion.identity);
    }

    public void MageButtonClicked()
    {
        GameObject mage = Instantiate(magePrefab, spawnPos, Quaternion.identity);
    }

    public void TankButtonClicked()
    {
        GameObject tank = Instantiate(tankPrefab, spawnPos, Quaternion.identity);
    }

    public void AssassinButtonClicked()
    {
        GameObject assassin = Instantiate(assasinPrefab, spawnPos, Quaternion.identity);
    }
}
