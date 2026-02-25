using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Holds refernces of selected cards
/// </summary>
public class CardSelectedEvent : IEvent
{
    public CardView Card;

    public CardSelectedEvent(CardView card)
    {
        Card = card;
    }
}
