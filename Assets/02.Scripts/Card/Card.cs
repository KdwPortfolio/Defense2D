using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CardName
{
    Desert, Volcano, Walkway, Wormhole, Tax, Missile
}

public enum CardType
{
    None, Environment, Road, Castle
}

public class Card : MonoBehaviour
{
    [SerializeField] private CardName cardName;
    [SerializeField] private CardType cardType;

    public CardName GetCardName()
    {
        return cardName;
    }

    public CardType GetCardType()
    {
        return cardType;
    }

    public void ClickCard()
    {
        CardManager.instance.AskUse(gameObject);
    }
}
