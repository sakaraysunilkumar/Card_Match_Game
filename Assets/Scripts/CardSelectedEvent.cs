using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Holds refernces of selected cards
/// </summary>
public class CardSelectedEvent : IEvent
{
    public CardModel Card;

    public CardSelectedEvent(CardModel card)
    {
        Card = card;
    }
}
