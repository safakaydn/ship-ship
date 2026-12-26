using System;
using System.Collections.Generic;
using UnityEngine;

// The gold and goods on the ship. Every item takes one cargo space.
public class ShipCargo : MonoBehaviour
{
    [Tooltip("Gold at the start of the game.")]
    [SerializeField, Min(0)] int startGold = 50;
    [Tooltip("How many items fit on the ship.")]
    [SerializeField, Min(1)] int space = 10;

    readonly Dictionary<Item, int> amounts = new();

    // Called after every trade.
    public event Action Changed;

    public int Gold { get; private set; }
    public int Space => space;

    public int UsedSpace
    {
        get
        {
            int used = 0;
            foreach (int amount in amounts.Values)
                used += amount;
            return used;
        }
    }

    public int AmountOf(Item item)
    {
        return amounts.GetValueOrDefault(item);
    }

    public bool CanBuy(int price)
    {
        return Gold >= price && UsedSpace < space;
    }

    public bool CanSell(Item item)
    {
        return AmountOf(item) > 0;
    }

    public void Buy(Item item, int price)
    {
        if (!CanBuy(price))
            return;

        Gold -= price;
        amounts[item] = AmountOf(item) + 1;
        Changed?.Invoke();
    }

    public void Sell(Item item, int price)
    {
        if (!CanSell(item))
            return;

        Gold += price;
        amounts[item]--;
        Changed?.Invoke();
    }

    void Awake()
    {
        Gold = startGold;
    }
}
