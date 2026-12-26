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

    void Awake()
    {
        Gold = startGold;
    }
}
