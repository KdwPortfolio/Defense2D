using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
    Animator anim;
    string type;

    void Start()
    {
        type = gameObject.tag.ToString();
    }

    void Move(string type)
    {

    }
}
