using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CardName
{
    Desert, Volcano, Walkway, Wormhole, Tax, Missile
}

public class Card : MonoBehaviour
{
    [SerializeField] private CardName cardName;
    [SerializeField] private CardType cardType;

    [SerializeField] private Sprite[] backGround;
    [SerializeField] private GameObject[] roadObject;
    [SerializeField] private GameObject[] castleObject;

    private void UseCard()
    {
        if (cardType == CardType.Enviornment)
        {
            if (cardName == CardName.Desert)
            {
                Desert();
            }
            else if (cardName == CardName.Volcano)
            {
                Volcano();
            }
        }
        else if (cardType == CardType.Road)
        {
            if (cardName == CardName.Walkway)
            {
                Walkway();
            }
            else if (cardName == CardName.Wormhole)
            {
                Wormhole();
            }
        }
        else if (cardType == CardType.Castle)
        {
            if (cardName == CardName.Tax)
            {
                Tax();
            }
            else if (cardName == CardName.Missile)
            {
                Missile();
            }
        }
    }

    private void Desert()
    {

    }

    private void Volcano()
    {

    }
    private void Walkway()
    {

    }
    private void Wormhole()
    {

    }

    private void Tax()
    {

    }

    private void Missile()
    {

    }
}
